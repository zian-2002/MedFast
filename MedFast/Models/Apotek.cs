using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedFast.Models
{
    [Table("apotek")]
    public class Apotek
    {
        [Key]
        public int id_apotek { get; set; }

        public int id_admin { get; set; }

        public string nama_apotek { get; set; }

        public string? alamat { get; set; }

        public decimal latitude { get; set; }

        public decimal longitude { get; set; }

        public string? no_hp { get; set; }

        public string? jam_operasional { get; set; }
    }
}
