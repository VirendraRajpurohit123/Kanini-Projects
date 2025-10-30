using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace APIASSESSMENT.Model
{
    [Index(nameof(Name), nameof(Theatre), IsUnique = true)]
    public class Screen
    {
        [Key]
        public int ScreenId {  get; set; }
        public string Name {  get; set; }
        public string Theatre { get; set; } 
        
        [Range(1, int.MaxValue)]
        public int Capacity {  get; set; }
        public ICollection<Show>? Shows { get; set; }
    }
}
