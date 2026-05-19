namespace MedFast.DTOs
{
    public class CheckoutDTO
    {
        public int id_user { get; set; }

        public int id_apotek { get; set; }

        public int id_obat { get; set; }

        public int jumlah { get; set; }

        public string metode_pembayaran { get; set; }
    }
}