using Microsoft.AspNetCore.Mvc;
using MedFast.Data;
using MedFast.DTOs;
using MedFast.Models;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MedFast.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            var cekEmail = await _context.users
                .FirstOrDefaultAsync(x => x.email == dto.email);

            if (cekEmail != null)
            {
                return BadRequest(new
                {
                    message = "Email sudah digunakan"
                });
            }

            User user = new User
            {
                nama = dto.nama,
                email = dto.email,
                password = BCrypt.Net.BCrypt.HashPassword(dto.password),
                role = dto.role
            };

            _context.users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Register berhasil"
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var user = await _context.users
                .FirstOrDefaultAsync(x => x.email == dto.email);

            if (user == null)
            {
                return BadRequest(new
                {
                    message = "Email tidak ditemukan"
                });
            }

            bool validPassword = BCrypt.Net.BCrypt.Verify(dto.password, user.password);

            if (!validPassword)
            {
                return BadRequest(new
                {
                    message = "Password salah"
                });
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.id_user.ToString()),
                new Claim(ClaimTypes.Email, user.email),
                new Claim(ClaimTypes.Role, user.role)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]));

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                user.nama,
                user.email,
                user.role
            });
        }
    }
}