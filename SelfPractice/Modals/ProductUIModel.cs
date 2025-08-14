using System.ComponentModel.DataAnnotations;

namespace SelfPractice.Modals
{
    public class ProductUIModel
    {
        
        public int Id { get; set; }

        [Required]
        public string ProductName { get; set; } = string.Empty;
        [Required]
        public DateOnly ProductDate { get; set; }
        [Required]
        public DateOnly ExpiryDate { get; set; }
        [Required]
        public double Cost { get; set; }
        [Required]
        public int offer { get; set; }
        [Required]
        public string ProductDescription { get; set; } = string.Empty;
        [Required]
        public IFormFile ProductImage { get; set; }
    }
}
