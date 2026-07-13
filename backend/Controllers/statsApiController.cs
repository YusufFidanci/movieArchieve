using Microsoft.AspNetCore.Mvc;
using movieArchieve.Data;

namespace movieArchieve.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class statsApiController : Controller
    {
        private readonly AppDbContext _context;
        public statsApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult getStats()
        {
            var stats = new
            {
                movieCount = _context.movie.Count(),
                userCount = _context.user.Count(),
                actorCount = _context.actor.Count(),
                directorCount = _context.director.Count()
            };
            return Ok(stats);
        }
    }
}