using System.ComponentModel.DataAnnotations;

namespace APIASSESSMENT.Model
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public DateTime BookingDate { get; set; }= DateTime.Now;
        public decimal TotalAmount { get; set; }
        public ICollection<BookingShow> BookingShows { get; set; }
    }
}
