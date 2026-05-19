using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedFast.Data;
using MedFast.DTOs;
using MedFast.Models;
using Microsoft.AspNetCore.Authorization;

namespace MedFast.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PesananController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PesananController(AppDbContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout(
            CheckoutDTO dto)
        {
            var obat = await _context.obat
                .FirstOrDefaultAsync(x =>
                    x.id_obat == dto.id_obat);

            if (obat == null)
            {
                return BadRequest(new
                {
                    message = "Obat tidak ditemukan"
                });
            }

            decimal total =
                obat.harga * dto.jumlah;

            Pesanan pesanan = new Pesanan
            {
                id_user = dto.id_user,
                id_apotek = dto.id_apotek,
                total_harga = total,
                status_pesanan = "menunggu"
            };

            _context.pesanan.Add(pesanan);

            await _context.SaveChangesAsync();

            DetailPesanan detail =
                new DetailPesanan
                {
                    id_pesanan = pesanan.id_pesanan,
                    id_obat = dto.id_obat,
                    jumlah = dto.jumlah,
                    harga_satuan = obat.harga
                };

            _context.detail_pesanan.Add(detail);

            Pembayaran pembayaran =
                new Pembayaran
                {
                    id_pesanan = pesanan.id_pesanan,
                    metode_pembayaran =
                        dto.metode_pembayaran,
                    status_pembayaran =
                        "belum bayar"
                };

            _context.pembayaran.Add(pembayaran);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Checkout berhasil",
                total_harga = total
            });
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetPesanan()
        {
            var data = await _context.pesanan
                .ToListAsync();

            return Ok(data);
        }
    }
}
