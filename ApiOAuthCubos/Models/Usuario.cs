using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiOAuthCubos.Models
{
    [Table("USUARIOSCUBOS")]
    public class Usuario
    {
        [Key]
        [Column("ID_USUSARIO")]
        public int IdUsuario { get; set; }
        [Column("NOMBRE")]
        public string Nombre { get; set; }
        [Column("EMAIL")]
        public string Email { get; set; }
        [Column("PASS")]
        public string Pass { get; set; }
        [Column("imagen")]
        public string Avatar { get; set; }
    }
}
