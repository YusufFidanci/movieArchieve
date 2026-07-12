using Microsoft.AspNetCore.Mvc;
using movieArchieve.Data;
namespace movieArchieve.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class movieApiController : Controller
    {
        private readonly AppDbContext _context;
        public movieApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult getAll()
        {
            var movie = _context.movie.ToList();
            return Ok(movie);
        }

        [HttpGet("{id}")]
        public ActionResult getById(int id)
        {
            var movie = _context.movie.Find(id);
            if (movie == null)
            {
                return NotFound();
            }
            return Ok(movie);
        }

        [HttpPost]
        public ActionResult create([FromBody] MovieRequest request)
        {
            var movie = new Entities.Movie
            {
                title = request.title,
                overview = request.overview,
                releaseDate = request.releaseDate,
                runtimeMinutes = request.runtimeMinutes,
                rating = request.rating,
                directorID = request.directorID,
                languageID = request.languageID,
                trailerUrl = request.trailerUrl,
                posterUrl = request.posterUrl
            };
            _context.movie.Add(movie);
            _context.SaveChanges();
            return CreatedAtAction(nameof(getById), new { id = movie.movieID }, movie);
        }

        [HttpDelete("{id}")]
        public ActionResult delete(int id)
        {

            var movie = _context.movie.Find(id);

            if (movie == null)
            {
                return NotFound();
            }

            _context.movie.Remove(movie);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpPut("{id}")]
        public ActionResult update(int id, [FromBody] MovieRequest request)
        {
            var movie = _context.movie.Find(id);
            if (movie == null)
            {
                return NotFound();
            }
            movie.title = request.title;
            movie.overview = request.overview;
            movie.releaseDate = request.releaseDate;
            movie.runtimeMinutes = request.runtimeMinutes;
            movie.rating = request.rating;
            movie.trailerUrl = request.trailerUrl;
            movie.posterUrl = request.posterUrl;
            _context.SaveChanges();
            return Ok(movie);
        }

        public class MovieRequest
        {
            public string title { get; set; }
            public string overview { get; set; }
            public DateTime releaseDate { get; set; }
            public int runtimeMinutes { get; set; }
            public double rating { get; set; }
            public int? directorID { get; set; }
            public int? languageID { get; set; }
            public string? trailerUrl { get; set; }
            public string? posterUrl { get; set; }
        }
    }
}
