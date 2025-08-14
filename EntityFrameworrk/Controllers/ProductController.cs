using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EntityFrameworrk.Repository;
using EntityFrameworrk.DataAccessLayer;
using EntityFrameworrk.Modals;

namespace EntityFrameworrk.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        public IProductRepository ProductRepository;

        public ProductController(IProductRepository productRepository)
        {
            ProductRepository = productRepository;
        }

        [HttpGet]
        public IActionResult GetAllProduct()
        {
            return Ok();
        }

    }
}
