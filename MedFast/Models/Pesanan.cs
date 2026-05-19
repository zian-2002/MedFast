using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedFast.Models
{
    [Table("pesanan")]
    public class Pesanan
    {
        [Key]
        public int id_pesanan { get; set; }

        public int id_user { get; set; }

        public int id_apotek { get; set; }

        public DateTime tanggal_pesanan { get; set; } =
            DateTime.Now;

        public decimal total_harga { get; set; }

        public string status_pesanan { get; set; }
    }
}