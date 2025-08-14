using System.ComponentModel.DataAnnotations;

namespace EntityFrameworrk.Modals
{
    public class ProductsModel
    {
        [Key]
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int Price { get; set; }

        public int Quantity { get; set; }
    }
}
