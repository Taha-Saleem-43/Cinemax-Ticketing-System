using Ticketing.BLL.Interfaces;
using Ticketing.BLL.Services;
using Ticketing.DAL.Repositories;

namespace Ticketing.BLL
{
    /// <summary>
    /// Composition root — the single place that wires BLL services to concrete DAL
    /// repositories. Living in the BLL lets the Presentation layer depend only on the
    /// BLL (and Entities), never directly on the DAL.
    /// </summary>
    public static class ServiceFactory
    {
        public static IAuthService Auth()
        {
            return new AuthService(new UserRepository());
        }

        public static IMovieService Movies()
        {
            return new MovieService(new MovieRepository());
        }

        public static IPosterService Posters()
        {
            return new PosterService();
        }

        public static ICinemaHallService Halls()
        {
            return new CinemaHallService(new CinemaHallRepository());
        }

        public static IBookingService Bookings()
        {
            return new BookingService(new BookingRepository(), new ShowtimeRepository(),
                                      new CinemaHallRepository());
        }

        public static IReportService Reports()
        {
            return new ReportService(new ReportRepository());
        }

        public static IShowtimeService Showtimes()
        {
            return new ShowtimeService(new ShowtimeRepository(), new CinemaHallRepository());
        }
    }
}
