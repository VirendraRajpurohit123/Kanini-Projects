using APIASSESSMENT.Model;
using Microsoft.EntityFrameworkCore;

namespace APIASSESSMENT
{
    public class Service
    {

        private readonly MovirRepo _repo;
        public Service(MovirRepo repo)
        {
            _repo = repo;
        }
        public async Task<IEnumerable<Movie>> GetAllMovies()
        {
            return await _repo.GetAllMovies();
        }

        public async Task<Movie> PostMovie(Movie entity)
        {
         return await _repo.PostMovie(entity);

        }

        public async Task<IEnumerable<Screen>> GetALlScreens()
        {
            return await _repo.GetALlScreens();
        }

        public async Task<Booking> GetBookingById(int id)
        {
            return await _repo.GetBookingById(id);
        }

        public async Task<Screen> PostScreen(Screen entity)
        {
          return await _repo.PostScreen(entity);
        }
        public async Task<Show> PostShow(Show entity)
        {
            return await _repo.PostShow(entity);
        }
    }
}
