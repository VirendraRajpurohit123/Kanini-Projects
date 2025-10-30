using APIASSESSMENT.Model;

namespace APIASSESSMENT
{
    public interface ITicketBooking
    {
        Task<IEnumerable<Movie>> GetAllMovies();
        Task<Movie> PostMovie(Movie entity);
        Task<IEnumerable<Screen>> GetALlScreens();
        Task<Screen> PostScreen(Screen entity);
        Task<Booking> GetBookingById(int id);

        Task<Show> PostShow(Show entity);

    }
}
