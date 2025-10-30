using APIASSESSMENT.Model;
using Azure.Core;
using Microsoft.EntityFrameworkCore;

namespace APIASSESSMENT
{
    public class MovirRepo : ITicketBooking
    {
        private readonly AssessmentDBContext _context;
        public MovirRepo(AssessmentDBContext context)
        {
            _context = context;
        }

       public async Task<IEnumerable<Movie>> GetAllMovies()
        {
            return await _context.Movies.Include(s=>s.Shows).ToListAsync();
        }

       public async Task<Movie> PostMovie( Movie entity)
        {
            _context.Movies.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
            
        }

       public async Task<IEnumerable<Screen>> GetALlScreens()
        {
           return await _context.Screens.Include(s=>s.Shows).ToListAsync();
        }

       public async  Task<Booking> GetBookingById(int id)
        {
            Booking bk = _context.Bookings.FirstOrDefault(x => x.BookingId == id);
            if (bk == null)
            {
                throw new KeyNotFoundException("BOoking for this id is not available");
            }
            return bk;
        }

       public async Task<Screen> PostScreen(Screen entity)
        {
          await _context.Screens.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

       public async Task<Show> PostShow(Show entity)
        {
            var movie = await _context.Movies.FindAsync(entity.MovieId);
            Show show = new Show
            {
                ShowId = entity.ShowId,
                MovieId = entity.MovieId,
                ScreenId = entity.ScreenId,
                StartsAt = entity.StartsAt,
                EndsAt = entity.StartsAt.AddMinutes(movie.DurationMins),
                PricePerTicket = entity.PricePerTicket
            };
            _context.Shows.Add(show);
            await _context.SaveChangesAsync();
            return show;
        }
    }
}
