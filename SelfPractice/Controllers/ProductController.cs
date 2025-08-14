using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelfPractice.Modals;
using SelfPractice.Repsitory;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SelfPractice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository productRepository;

        public ProductsController(IProductRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<ProductDBModals>>> GetAllProducts()
        {
            var products = await productRepository.GetAllProduct();
            return Ok(products);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<ProductDBModals>> GetProductById(int id)
        {
            var product = await productRepository.GetProductByID(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult> AddProduct([FromForm] ProductDBModals productDBModals)
        {
            if (productDBModals.Photo != null)
            {
                string uniqueFileName = productDBModals.Photo.FileName;
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "uploads");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await productDBModals.Photo.CopyToAsync(fileStream);
                }

                productDBModals.ProductImage = "uploads/" + uniqueFileName;
            }

            var result = await productRepository.AddProduct(productDBModals);
            if (result)
            {
                return CreatedAtAction(nameof(GetProductById), new { id = productDBModals.Id }, productDBModals);
            }
            return BadRequest();
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> UpdateProduct(int id, [FromForm] ProductDBModals productDBModals)
        {
            var result = await productRepository.UpdateProduct(id, productDBModals);
            if (result)
            {
                return NoContent();
            }
            return NotFound();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            var result = await productRepository.DeleteProductById(id);
            if (result)
            {
                return NoContent();
            }
            return NotFound();
        }
    }
}



//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using SelfPractice.Modals;
//using SelfPractice.Repsitory;
//using System.Collections.Generic;
//using System.Threading.Tasks;

//namespace SelfPractice.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    [Authorize]
//    public class ProductsController : ControllerBase
//    {
//        private readonly IProductRepository productRepository;

//        public ProductsController(IProductRepository productRepository)
//        {
//            this.productRepository = productRepository;
//        }

//        [HttpGet]
//        [AllowAnonymous]
//        public async Task<ActionResult<List<ProductDBModals>>> GetAllProducts()
//        {
//            var products = await productRepository.GetAllProduct();
//            return Ok(products);
//        }

//        [HttpGet("{id}")]
//        [AllowAnonymous]
//        public async Task<ActionResult<ProductDBModals>> GetProductById(int id)
//        {
//            var product = await productRepository.GetProductByID(id);
//            if (product == null)
//            {
//                return NotFound();
//            }
//            return Ok(product);
//        }

//        [HttpPost]
//        [Authorize(Roles = "Admin")]
//        public async Task<ActionResult> AddProduct([FromForm]ProductDBModals productDBModals)
//        {
//            var result = await productRepository.AddProduct(productDBModals);
//            if (result)
//            {
//                return CreatedAtAction(nameof(GetProductById), new { id = productDBModals.Id }, productDBModals);
//            }
//            return BadRequest();
//        }

//        [HttpPut("{id}")]
//        [Authorize(Roles = "Admin")]
//        public async Task<ActionResult> UpdateProduct(int id, ProductDBModals productDBModals)
//        {
//            var result = await productRepository.UpdateProduct(id, productDBModals);
//            if (result)
//            {
//                return NoContent();
//            }
//            return NotFound();
//        }

//        [HttpDelete("{id}")]
//        [Authorize(Roles = "Admin")]
//        public async Task<ActionResult> DeleteProduct(int id)
//        {
//            var result = await productRepository.DeleteProductById(id);
//            if (result)
//            {
//                return NoContent();
//            }
//            return NotFound();
//        }
//    }
//}
