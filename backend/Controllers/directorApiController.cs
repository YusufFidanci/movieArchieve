using Microsoft.AspNetCore.Mvc;
using movieArchieve.Data;
using movieArchieve.Entities;

namespace movieArchieve.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class directorApiController : Controller
    {
        private readonly AppDbContext _context;
        public directorApiController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult getAll()
        {
            var director = _context.director.ToList();
            return Ok(director);
        }

        [HttpPost]
        public IActionResult create([FromBody] Director director)
        {
            _context.director.Add(director);
            _context.SaveChanges();
            return Ok(director);
        }


        [HttpGet("{id}")]
        public IActionResult getById(int id)
        {
            var director = _context.director.Find(id);
            if (director == null)
            {
                return NotFound();
            }
            return Ok(director);
        }

        [HttpPut("{id}")]
        public IActionResult update(int id, [FromBody] Director updatedDirector)
        {
            var director = _context.director.Find(id);
            if (director == null)
            {
                return NotFound();
            }

            director.fullName = updatedDirector.fullName;
            director.age = updatedDirector.age; 
            director.rating = updatedDirector.rating;
            director.posterUrl = updatedDirector.posterUrl;

            _context.SaveChanges();
            return Ok(director);
        }

        [HttpDelete("{id}")]
        public IActionResult delete(int id)
        {
            var director = _context.director.Find(id);
            if (director == null)
            {
                return NotFound();
            }

            _context.director.Remove(director);
            _context.SaveChanges();
            return Ok();
        }

    }
}
