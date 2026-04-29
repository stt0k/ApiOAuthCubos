namespace ApiOAuthCubos.Models
{
    public class ClienteModel
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Avatar { get; set; }

        // Add Imagen alias so frontends expecting 'imagen' receive the avatar URL/base64.
        public string Imagen
        {
            get => this.Avatar;
            set => this.Avatar = value;
        }
    }
}
