using ApiOAuthCubos.Data;
using ApiOAuthCubos.Models;
using ApiOAuthCubos.Services;
using Microsoft.EntityFrameworkCore;

namespace ApiOAuthCubos.Repositories
{
    public class RepositoryCubos
    {
        private CubosContext context;
        private ServiceStorageBlob service;

        public RepositoryCubos(CubosContext context, ServiceStorageBlob service)
        {
            this.context = context;
            this.service = service;
        }

        public async Task<List<Cubo>> GetCubosAsync()
        {
            var consulta = from datos in context.Cubos select datos;
            List<Cubo> cubos = await consulta.ToListAsync();

            foreach (var z in cubos)
            {
                if (!string.IsNullOrEmpty(z.Imagen) && !z.Imagen.StartsWith("http") && !z.Imagen.StartsWith("data:"))
                {
                    string blobName = z.Imagen;
                    // Remove old prefix if present
                    if (blobName.StartsWith("CUBOS/", StringComparison.OrdinalIgnoreCase))
                        blobName = blobName.Substring("CUBOS/".Length);
                    if (blobName.StartsWith("/"))
                        blobName = blobName.Substring(1);

                    z.Imagen = this.service.GetBlobUrl("cubos", blobName);
                }
            }

            return cubos;
        }

        public async Task<Cubo> GetCuboAsync(int id)
        {
            Cubo cubo = await this.context.Cubos.FindAsync(id);
            if (cubo != null && !string.IsNullOrEmpty(cubo.Imagen) && !cubo.Imagen.StartsWith("http") && !cubo.Imagen.StartsWith("data:"))
            {
                string blobName = cubo.Imagen;
                if (blobName.StartsWith("CUBOS/", StringComparison.OrdinalIgnoreCase))
                    blobName = blobName.Substring("CUBOS/".Length);
                if (blobName.StartsWith("/"))
                    blobName = blobName.Substring(1);

                cubo.Imagen = this.service.GetBlobUrl("cubos", blobName);
            }
            return cubo;
        }

        public async Task<List<Cubo>> GetCuboByMarcaAsync(string marca)
        {
            return await context.Cubos.Where(e => e.Marca == marca).ToListAsync();
        }

        public async Task<List<string>> GetMarcasAsync()
        {
            return await this.context.Cubos.Select(c => c.Marca).Distinct().ToListAsync();
        }

        public async Task<int> GetMaxIdUser()
        {
            if (this.context.Usuarios.Count() == 0)
            {
                return 1;
            }
            else
            {
                return await this.context.Usuarios.MaxAsync(u => u.IdUsuario) + 1;
            }
        }

        public async Task CreateUsuarioAsync(string nombre, string email, string pass, string avatar)
        {
            Usuario user = new Usuario();
            user.IdUsuario = await this.GetMaxIdUser();
            user.Nombre = nombre;
            user.Email = email;
            user.Pass = pass;
            user.Avatar = avatar ?? "";
            await this.context.Usuarios.AddAsync(user);
            await this.context.SaveChangesAsync();
        }

        public async Task<Usuario> LoginUserAsync(string email, string pass)
        {
            return await context.Usuarios.Where(e => e.Email == email && e.Pass == pass).FirstOrDefaultAsync();
        }

        public async Task<Usuario> PerfilUsuario(int id)
        {
            return await context.Usuarios.Where(e => e.IdUsuario == id).FirstOrDefaultAsync();
        }

        public async Task<List<Cubo>> GetCubosBlobAsync()
        {
            // Keep for backward compatibility but return full blob urls
            List<Cubo> cubos = await this.context.Cubos.ToListAsync();

            foreach (Cubo z in cubos)
            {
                if (!string.IsNullOrEmpty(z.Imagen) && !z.Imagen.StartsWith("http") && !z.Imagen.StartsWith("data:"))
                {
                    string blobName = z.Imagen;
                    if (blobName.StartsWith("CUBOS/", StringComparison.OrdinalIgnoreCase))
                        blobName = blobName.Substring("CUBOS/".Length);
                    if (blobName.StartsWith("/"))
                        blobName = blobName.Substring(1);

                    z.Imagen = this.service.GetBlobUrl("cubos", blobName);
                }
            }

            return cubos;
        }

        public async Task<ClienteModel> PerfilUsuarioBlobAsync(int id)
        {
            Usuario usuario = await this.context.Usuarios.Where(x => x.IdUsuario == id).FirstOrDefaultAsync();

            ClienteModel model = new ClienteModel
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                Avatar = usuario.Avatar
            };

            if (!string.IsNullOrEmpty(usuario.Avatar))
            {
                if (!usuario.Avatar.StartsWith("http") && !usuario.Avatar.StartsWith("data:"))
                {
                    string blobName = usuario.Avatar;
                    if (blobName.StartsWith("USUARIOS/", StringComparison.OrdinalIgnoreCase))
                        blobName = blobName.Substring("USUARIOS/".Length);
                    if (blobName.StartsWith("/"))
                        blobName = blobName.Substring(1);

                    // Use SAS URL for private avatares container
                    model.Avatar = this.service.GetBlobSasUrl("avatares", blobName);
                }
                else
                {
                    model.Avatar = usuario.Avatar;
                }
            }

            return model;
        }

        public async Task<List<Pedido>> GetCompraUsuarioAsync(int id)
        {
            return await this.context.Pedidos
                .Where(x => x.IdUsuario == id)
                .ToListAsync();
        }
        public async Task<int> GetMaxPedidoIdAsync()
        {
            if (!await this.context.Pedidos.AnyAsync())
            {
                return 1;
            }
            return await this.context.Pedidos.MaxAsync(x => x.IdPedido) + 1;
        }

        public async Task RealizarPedido(int idUsuario, List<int> idsCubos)
        {
            int idPedido = await this.GetMaxPedidoIdAsync();
            //DateTime fecha = DateTime.Now;
            DateTime fecha = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "Romance Standard Time");

            List<Pedido> pedidos = new List<Pedido>();

            foreach (int idCubo in idsCubos)
            {
                Pedido pedido = new Pedido
                {
                    IdPedido = idPedido,
                    IdCubo = idCubo,
                    IdUsuario = idUsuario,
                    Fecha = fecha
                };

                pedidos.Add(pedido);
                idPedido++;
            }

            await this.context.Pedidos.AddRangeAsync(pedidos);
            await this.context.SaveChangesAsync();
        }
    }
}
