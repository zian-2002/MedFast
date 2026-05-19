using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedFast.Data;
using MedFast.Models;
using Microsoft.AspNetCore.Authorization;

namespace MedFast.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ObatController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ObatController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetObat()
        {
            var data = await _context.obat.ToListAsync();
            return Ok(data);
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<IActionResult> TambahObat(Obat obat)
        {
            _context.obat.Add(obat);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Obat berhasil ditambahkan"
            });
        }

        [Authorize(Roles = "admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateObat(int id, Obat request)
        {
            var obat = await _context.obat.FindAsync(id);

            if (obat == null)
            {
                return NotFound();
            }

            obat.nama_obat = request.nama_obat;
            obat.deskripsi = request.deskripsi;
            obat.kategori = request.kategori;
            obat.harga = request.harga;
            obat.gambar = request.gambar;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Obat berhasil diupdate"
            });
        }

        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteObat(int id)
        {
            var obat = await _context.obat.FindAsync(id);

            if (obat == null)
            {
                return NotFound();
            }

            _context.obat.Remove(obat);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Obat berhasil dihapus"
            });
        }
    }
}
