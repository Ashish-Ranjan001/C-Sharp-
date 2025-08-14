using System.ComponentModel.DataAnnotations.Schema;

namespace SelfPractice.Modals
{
    public class ProductDBModals
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public DateOnly ProductDate { get; set; }
        public DateOnly ExpiryDate { get; set; }
        public double Cost { get; set; }
        public int Offer { get; set; }
        public string ProductDescription { get; set; } = string.Empty;
        public string ProductImage { get; set; }
        [NotMapped]
        public IFormFile Photo { get; set; }
    }
}
