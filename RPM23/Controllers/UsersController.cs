using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RPM23.Models;
using System.Linq;
using System.Threading.Tasks;

namespace RPM23.Controllers
{
    [Route("api/[controller]")]  // ← ДОЛЖНО БЫТЬ ТАК!
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly StoreDbContext _context;

        public UsersController(StoreDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserLogin == request.Login && u.UserPassword == request.Password);

            if (user == null)
                return Unauthorized(new { message = "Неверный логин или пароль" });

            return Ok(new { user.UserSurname, user.UserName });
        }

        public class LoginRequest
        {
            public string Login { get; set; }
            public string Password { get; set; }
        }
    }
}