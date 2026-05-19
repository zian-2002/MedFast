using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedFast.Data;
using MedFast.Models;
using Microsoft.AspNetCore.Authorization;

namespace MedFast.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApotekController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ApotekController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetApotek()
        {
            var data = await _context.apotek.ToListAsync();

            return Ok(data);
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<IActionResult> TambahApotek(Apotek apotek)
        {
            _context.apotek.Add(apotek);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Apotek berhasil ditambahkan"
            });
        }

        [Authorize(Roles = "admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateApotek(int id, Apotek request)
        {
            var apotek = await _context.apotek.FindAsync(id);

            if (apotek == null)
            {
                return NotFound();
            }

            apotek.nama_apotek = request.nama_apotek;
            apotek.alamat = request.alamat;
            apotek.latitude = request.latitude;
            apotek.longitude = request.longitude;
            apotek.no_hp = request.no_hp;
            apotek.jam_operasional = request.jam_operasional;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Apotek berhasil diupdate"
            });
        }
    }
}