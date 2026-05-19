using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedFast.Models
{
    [Table("pembayaran")]
    public class Pembayaran
    {
        [Key]
        public int id_pembayaran { get; set; }

        public int id_pesanan { get; set; }

        public string metode_pembayaran { get; set; }

        public string status_pembayaran { get; set; }

        public DateTime tanggal_pembayaran { get; set; } =
            DateTime.Now;
    }
}