using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace APIASSESSMENT.Model
{
    
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        [Required]
        public string Title { get; set; }

        public string Language { get; set; }
       
        [Range(31, int.MaxValue)]
        public int DurationMins { get; set; }
      
        public ICollection<Show>? Shows { get; set; }
    }
}

