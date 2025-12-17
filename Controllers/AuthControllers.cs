using JwtAuthDemo.Data;
using JwtAuthDemo.Models;
using JwtAuthDemo.DTOs;
using JwtAuthDemo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using System.Reflection.Metadata.Ecma335;


namespace JwtAuthDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly TokenService _tokenService;
            public AuthController(AppDbContext db, TokenService tokenService)
        {
            _db = db;
            _tokenService = tokenService;
        }
        [HttpPost("register")]
        public  async Task<IActionResult> Register(RegisterRequest req)
        {
            if (await _db.Users.AnyAsync(x => x.Username == req.Username))
                return BadRequest("user exist");

            var user = new User
            {
                Username = req.Username,
                PasswordHash = Hash(req.Password),
                Role = req.Role
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Ok("Registered");

        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest req)
        {
            var user = await _db.Users.FirstOrDefaultAsync(x => x.Username == req.Username);

            if (user == null)
                return Unauthorized();
            if (user.PasswordHash != Hash(req.Password))
                return Unauthorized();
            var token = _tokenService.GenerateToken(user);
            return Ok(new { token });
        }


        private string Hash(string input)
        {
            using var sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);

        }
       
    }
}
