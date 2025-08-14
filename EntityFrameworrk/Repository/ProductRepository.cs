using EntityFrameworrk.Modals;
using EntityFrameworrk.DataAccessLayer;
namespace EntityFrameworrk.Repository

{
    public class ProductRepository:IProductRepository
    {
        private readonly RegisterDBContext registerDBContext;

        public ProductRepository(RegisterDBContext registerDBContext)
        {
            this.registerDBContext = registerDBContext;
        }

        public ProductsModel AddProduct(ProductsModel product)
        {
            registerDBContext.Products.Add(product);
            registerDBContext.SaveChanges();
            return product;
        }

        public int DeleteProductById(int id)
        {
            var product = registerDBContext.Products.FirstOrDefault(p => p.ProductID == id);
            if (product != null)
            {
                registerDBContext.Products.Remove(product);
                return registerDBContext.SaveChanges();
            }
            return 0;
        }

        public List<ProductsModel> GetAllProduct()
        {
            return registerDBContext.Products.ToList();
        }

        public ProductsModel GetProductById(int id)
        {
            var product = registerDBContext.Products.FirstOrDefault(p => p.ProductID == id);
            return product;
        }
        public int UpdateProduct(int id, ProductsModel model)
        {
            var product = registerDBContext.Products.FirstOrDefault(p => p.ProductID == id);
            if (product != null)
            {
                product.ProductName = model.ProductName;
                product.Description = model.Description;
                product.Price = model.Price;
                product.Quantity = model.Quantity;
                return registerDBContext.SaveChanges();
            }
            return 0;
        }
    }
}
