using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedFast.Models
{
    [Table("obat")]
    public class Obat
    {
        [Key]
        public int id_obat { get; set; }

        public string nama_obat { get; set; }

        public string? deskripsi { get; set; }

        public string? kategori { get; set; }

        public decimal harga { get; set; }

        public string? gambar { get; set; }
    }
}
