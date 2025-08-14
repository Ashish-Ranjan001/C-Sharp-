using EntityFrameworrk.Modals;
namespace EntityFrameworrk.Repository
{
    public interface IProductRepository
    {
        List<ProductsModel> GetAllProduct();
        ProductsModel GetProductById(int id);
        ProductsModel AddProduct(ProductsModel product);
        int DeleteProductById(int id);
        int UpdateProduct(int id,ProductsModel model);



    }
}
