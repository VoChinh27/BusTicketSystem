using Microsoft.AspNetCore.Mvc;
using BusTicket.Services.CustomerService.Data;
using BusTicket.Services.CustomerService.Services;
using BusTicket.Services.CustomerService.Models;
using BusTicket.Shared.DTOs;
using System.Linq;

namespace BusTicket.Services.CustomerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly CustomerDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(CustomerDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto login)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == login.Username && u.Password == login.Password);
            if (user == null) return Unauthorized("Sai thông tin đăng nhập");

            var token = _jwtService.GenerateToken(user);
            return Ok(new { Token = token, UserId = user.Id, Role = user.Role });
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
            return Ok("Đăng ký thành công");
        }

        // Lấy danh sách toàn bộ khách hàng
        [HttpGet("users")]
        public IActionResult GetAllUsers()
        {
            var users = _context.Users.Select(u => new { u.Id, u.Username, u.FullName, u.Role }).ToList();
            return Ok(users);
        }
    }
}