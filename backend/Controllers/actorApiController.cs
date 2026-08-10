using Microsoft.AspNetCore.Mvc;
using movieArchieve.Data;
using movieArchieve.Entities;

namespace movieArchieve.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class actorApiController : Controller
    {
        private readonly AppDbContext _context;
        public actorApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult getAll()
        {
            var actor = _context.actor.ToList();
            return Ok(actor);
        }

        [HttpGet("{id}")]
        public IActionResult getById(int id)
        {
            var actor = _context.actor.Find(id);
            if (actor == null)
            {
                return NotFound();
            }
            return Ok(actor);
        }

        [HttpPost]
        public IActionResult create([FromBody] Actor actor)
        {
            _context.actor.Add(actor);
            _context.SaveChanges();
            return Ok(actor);
        }

        [HttpPut("{id}")]
        public IActionResult update(int id, [FromBody] Actor updatedActor)
        {
            var actor = _context.actor.Find(id);
            if (actor == null)
            {
                return NotFound();
            }

            actor.fullName = updatedActor.fullName;
            actor.age = updatedActor.age;
            actor.posterUrl = updatedActor.posterUrl;

            _context.SaveChanges();
            return Ok(actor);
        }

        [HttpDelete("{id}")]
        public IActionResult delete(int id)
        {
            var actor = _context.actor.Find(id);
            if (actor == null)
            {
                return NotFound();
            }

            _context.actor.Remove(actor);
            _context.SaveChanges();
            return Ok();
        }
    }
}