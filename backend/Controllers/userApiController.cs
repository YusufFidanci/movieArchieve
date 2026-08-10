using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using movieArchieve.Data;
using movieArchieve.Entities;
namespace movieArchieve.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class userApiController : Controller
    {
        private readonly AppDbContext _context;
        public userApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult getAll()
        {
            var users = _context.user.ToList();
            return Ok(users);
        }


        [HttpPost]
        public IActionResult create([FromBody] User user)
        {
            _context.user.Add(user);
            _context.SaveChanges();
            return Ok(user);
        }


        [HttpGet("{id}")]
        public IActionResult getById(int id)
        {
            var user = _context.user.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }
        [HttpDelete("{id}")]
        public IActionResult delete(int id)
        {
            var user = _context.user.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            _context.user.Remove(user);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpPut("{id}")]
        public IActionResult update(int id, [FromBody] User updatedUser)
        {
            var user = _context.user.Find(id);
            if (user == null)
            {
                return NotFound();
            }

            user.username = updatedUser.username;
            user.email = updatedUser.email;
            user.passwordHash = updatedUser.passwordHash;

            _context.SaveChanges();
            return Ok(user);
        }

        [HttpPut("{id}/role")]
        public IActionResult updateRole(int id, [FromBody] RoleRequest request)
        {
            var user = _context.user.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            user.role = request.role;
            _context.SaveChanges();
            return Ok(user);
        }

        [HttpPost("login")]
        public IActionResult login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.username) || string.IsNullOrEmpty(request.password))
            {
                return BadRequest(new { message = "Username and password are required." });
            }

            var user = _context.user.FirstOrDefault(u => u.username == request.username);

            if (user == null || user.passwordHash != request.password)
            {
                return Unauthorized(new { message = "Invalid username or password." });
            }

            return Ok(new
            {
                message = "Login successful.",
                userId = user.userID,
                username = user.username,
                email = user.email,
                role = user.role
            });
        }

        public class LoginRequest
        {
            public string username { get; set; }
            public string password { get; set; }
        }

        public class RoleRequest
        {
            public string role { get; set; }
        }
    }
}
