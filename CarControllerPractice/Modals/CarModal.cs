using System.ComponentModel.DataAnnotations;
using Microsoft.VisualBasic;

namespace CarControllerPractice.Modals
{
    public class CarModal
    {
        [Required]
        public int id { get; set; }

        [Required]
        [StringLength(20)]
        public string CarName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Comapany { get; set; } = string.Empty;

        [Required]
        public DateTime DOM { get; set; }

        [Required]
        [Range(0, 1000000)]
        public double Price { get; set; }

        public static implicit operator List<object>(CarModal v)
        {
            throw new NotImplementedException();
        }
    }
}
