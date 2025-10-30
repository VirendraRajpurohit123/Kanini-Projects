using Microsoft.EntityFrameworkCore;

namespace APIASSESSMENT.Model
{

    [Index(nameof(BookingId) , nameof(ShowId) , IsUnique =true)]
    public class BookingShow
    {
        public int BookingId { get; set; }
        public int ShowId { get; set; }
        public Show Show { get; set; }
        public int SeatCount {  get; set; }
        public decimal SubTotal {  get; set; }
        public Booking Booking { get; set; }

    }
}
