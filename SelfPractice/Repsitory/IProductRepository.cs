using SelfPractice.Modals;

namespace SelfPractice.Repsitory
{
    public interface IProductRepository
    {
        Task<List<ProductDBModals>> GetAllProduct();
        Task<ProductDBModals> GetProductByID(int id);  
        Task<bool> DeleteProductById(int id);
        Task<bool> AddProduct(ProductDBModals productDBModals);
        Task<bool> UpdateProduct(int id, ProductDBModals productDBModals);
    }
}
