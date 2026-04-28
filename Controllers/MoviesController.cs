using Microsoft.AspNetCore.Mvc;
using tjmodul9_103082400028.Models;

namespace tjmodul9_103082400028.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private static List<Movie> movies = new List<Movie>
        {
            new Movie
            {
                Title = "The Shawshank Redemption",
                Director = "Frank Darabont",
                Stars = new List<string>
                {
                    "Tim Robbins",
                    "Morgan Freeman"
                },
                Description = "Two imprisoned men bond over several years."
            },

            new Movie
            {
                Title = "The Godfather",
                Director = "Francis Ford Coppola",
                Stars = new List<string>
                {
                    "Marlon Brando",
                    "Al Pacino"
                },
                Description = "The aging patriarch of an organized crime dynasty transfers control to his son."
            },

            new Movie
            {
                Title = "The Dark Knight",
                Director = "Christopher Nolan",
                Stars = new List<string>
                {
                    "Christian Bale",
                    "Heath Ledger"
                },
                Description = "Batman faces the Joker in Gotham City."
            }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Movie>> Get()
        {
            return movies;
        }

        [HttpGet("{id}")]
        public ActionResult<Movie> Get(int id)
        {
            return movies[id];
        }

        [HttpPost]
        public ActionResult Post([FromBody] Movie movie)
        {
            movies.Add(movie);
            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            movies.RemoveAt(id);
            return Ok();
        }
    }
}