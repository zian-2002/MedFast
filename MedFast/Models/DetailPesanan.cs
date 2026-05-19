using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedFast.Models
{
    [Table("detail_pesanan")]
    public class DetailPesanan
    {
        [Key]
        public int id_detail { get; set; }

        public int id_pesanan { get; set; }

        public int id_obat { get; set; }

        public int jumlah { get; set; }

        public decimal harga_satuan { get; set; }
    }
}