using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedFast.Models
{
    [Table("stok_obat")]
    public class StokObat
    {
        [Key]
        public int id_stok { get; set; }

        public int id_apotek { get; set; }

        public int id_obat { get; set; }

        public int jumlah_stok { get; set; }
    }
}