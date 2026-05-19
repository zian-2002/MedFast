using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedFast.Data;
using MedFast.Models;
using Microsoft.AspNetCore.Authorization;

namespace MedFast.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StokObatController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StokObatController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetStok()
        {
            var data = await _context.stok_obat.ToListAsync();

            return Ok(data);
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<IActionResult> TambahStok(StokObat stok)
        {
            _context.stok_obat.Add(stok);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Stok berhasil ditambahkan"
            });
        }

        [Authorize(Roles = "admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStok(int id, StokObat request)
        {
            var stok = await _context.stok_obat.FindAsync(id);

            if (stok == null)
            {
                return NotFound();
            }

            stok.jumlah_stok = request.jumlah_stok;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Stok berhasil diupdate"
            });
        }
    }
}