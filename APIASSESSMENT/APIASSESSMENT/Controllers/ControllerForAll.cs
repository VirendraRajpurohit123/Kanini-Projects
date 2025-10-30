using Microsoft.AspNetCore.Mvc;
using APIASSESSMENT.Model;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;

namespace APIASSESSMENT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MainController : ControllerBase
    {
        private readonly Service _service;

        public MainController(Service service)
        {
            _service = service;
        }

        [Authorize]
        [HttpGet("movies")]
        public async Task<ActionResult<IEnumerable<Movie>>> GetAllMovies()
        {
            var movies = await _service.GetAllMovies();
            return Ok(movies);
        }

        [HttpPost("movies")]
        [Authorize(Roles ="Admin, User")]
        public async Task<ActionResult<Movie>> PostMovie([FromBody] Movie movie)
        {
            if (movie.DurationMins <= 30)
                return BadRequest("Duration must be greater than 30 minutes.");

            var result = await _service.PostMovie(movie);
            return Ok(result);
        }

        [HttpGet("screens")]
        public async Task<ActionResult<IEnumerable<Screen>>> GetAllScreens()
        {
            var screens = await _service.GetALlScreens();
            return Ok(screens);
        }

        [HttpPost("screens")]
        public async Task<ActionResult<Screen>> PostScreen([FromBody] Screen screen)
        {
            

            var result = await _service.PostScreen(screen);
            return Ok(result);
        }

        [HttpPost("shows")]
        public async Task<ActionResult<Show>> PostShow([FromBody] Show show)
        {
            var newshow = new Show

            {
                ShowId = show.ShowId,
                MovieId = show.MovieId,
                ScreenId = show.ScreenId,
                StartsAt = show.StartsAt,
                PricePerTicket = show.PricePerTicket
            };
            var result = await _service.PostShow(newshow);
            return Ok(result);
        }

        [HttpGet("bookings/{id}")]
        public async Task<ActionResult<Booking>> GetBookingById(int id)
        {
            var booking = await _service.GetBookingById(id);
            if (booking == null)
                return NotFound();

            return Ok(booking);
        }
    }
}