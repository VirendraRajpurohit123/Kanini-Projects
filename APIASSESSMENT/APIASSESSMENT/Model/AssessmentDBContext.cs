using Microsoft.EntityFrameworkCore;

namespace APIASSESSMENT.Model
{
    public class AssessmentDBContext :DbContext
    {

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Show> Shows { get; set; }
        public DbSet<Screen> Screens { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<BookingShow> BookingShows {  get; set; }
        public DbSet<User> Users { get; set; }
        public AssessmentDBContext(DbContextOptions<AssessmentDBContext > options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Movie>(
               x =>
               {
                   x.HasKey(x => x.MovieId);

                   x.HasCheckConstraint("CK", "DurationMins>30");

               } 
                );

            modelBuilder.Entity<Screen>(
                x =>
                {
                    x.HasCheckConstraint("CAPACITY", "Capacity>0");

                }
                );

            modelBuilder.Entity<Show>(
                x =>
                {
                    x.HasOne(s => s.Movie)
                     .WithMany(m => m.Shows)
                     .HasForeignKey(s => s.MovieId)
                     .OnDelete(DeleteBehavior.Restrict);

                    x.HasOne(s => s.Screen)
                          .WithMany(sc => sc.Shows)
                          .HasForeignKey(s => s.ScreenId)
                          .OnDelete(DeleteBehavior.Restrict);

                }
                );

            modelBuilder.Entity<BookingShow>(
                x =>
                {
                    x.HasKey(x => new { x.BookingId, x.ShowId });

                    x.HasOne(x => x.Booking)
                    .WithMany(x=>x.BookingShows)
                    .HasForeignKey(x => x.BookingId).OnDelete(DeleteBehavior.Restrict);

                    x.HasOne(x => x.Show)
                  .WithMany(x => x.BookingShows)
                  .HasForeignKey(x => x.BookingId)
                  .OnDelete(DeleteBehavior.Restrict);
                }
                );
            
        }
    }
}
