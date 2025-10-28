using Microsoft.AspNetCore.Mvc;
using StudentApi.Data;
using StudentApi.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Signup API
        [HttpPost("signup")]
        public async Task<IActionResult> Signup(User user)
        {
            if (await _context.Users.AnyAsync(x => x.Email == user.Email))
                return BadRequest("Email already exists!");

            user.Role = "User";
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User Registered!", user.Id });
        }

        // ✅ Login API
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == req.Email && x.PasswordHash == req.Password);

            if (user == null)
                return Unauthorized("Invalid email or password");

            return Ok(new
            {
                message = "Login Successful!",
                user.Id,
                user.FullName,
                user.Email,
                IsAdmin = (user.Role == "Admin")
            });
        }

        // ✅ Get all users
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users.Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                IsAdmin = (u.Role == "Admin")
            }));
        }

        // ✅ Get Single User (Profile)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound("User not found");

            return Ok(new
            {
                user.Id,
                user.FullName,
                user.Email,
                IsAdmin = (user.Role == "Admin")
            });
        }
    }

    public class LoginRequest
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}
