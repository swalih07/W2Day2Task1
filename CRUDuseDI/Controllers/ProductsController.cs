using CRUDuseDI.Model;
using CRUDuseDI.Service;
using Microsoft.AspNetCore.Mvc;

namespace CRUDuseDI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController:ControllerBase
    {
        private readonly ProductService _productService;
        public ProductsController(ProductService productService)
        {
            _productService = productService;
        }
        [HttpGet]
        public IActionResult GetAllProduct()
        {
            return Ok(_productService.GetAllProducts());
        }
        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            if (product == null)
            {
                return BadRequest("BadRequest");
            }

            _productService.AddProduct(product);
            return Ok(product);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id,Product updated)
        {
            var update = _productService.UpdateProduct(id, updated);
            if (!update)
            {
                return NotFound("not found");
            }
            return Ok(update);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var delete = _productService.DeleteProduct(id);
            if (!delete)
            {
                return NotFound("not Found");
            }
            return Ok("Delete Success");
        }
    }
}
