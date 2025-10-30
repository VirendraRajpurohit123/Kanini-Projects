using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIASSESSMENT.Model
{
    public class Show
    {
        [Key]
        public int ShowId {  get; set; }
        public int MovieId {  get; set; }
        [ForeignKey("MovieId")]
        public Movie? Movie { get; set; }
        public int ScreenId {  get; set; }
        [ForeignKey("ScreenId")]
        public Screen? Screen { get; set; }
        public DateTime StartsAt { get; set; }
        public DateTime EndsAt { get; set; }
        public decimal PricePerTicket {  get; set; }

        public ICollection<BookingShow>? BookingShows {  get; set; }


    }
}
