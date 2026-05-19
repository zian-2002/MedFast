using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedFast.Models
{
    [Table("users")]
    public class User
    {
        [Key]
        public int id_user { get; set; }

        public string nama { get; set; }

        public string email { get; set; }

        public string password { get; set; }

        public string? no_hp { get; set; }

        public string? alamat { get; set; }

        public string role { get; set; }
    }
}