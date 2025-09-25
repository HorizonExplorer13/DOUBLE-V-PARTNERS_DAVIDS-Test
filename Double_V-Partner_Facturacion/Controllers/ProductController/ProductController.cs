using Double_V_Partner_Facturacion.DTOs.Products;
using Double_V_Partner_Facturacion.IRepositories.Product;
using Microsoft.AspNetCore.Mvc;

namespace Double_V_Partner_Facturacion.Controllers.ProductController
{
    [ApiController]
    [Route("Api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository productRepository;

        public ProductController(IProductRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        [HttpGet]
        [Route("GetProducts")]
        public async Task<IActionResult> GetProducts()
        {
            var response = await productRepository.GetProductList();
            return Ok(response);
        }


        [HttpPost]
        [Route("CreateProduct")]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest productRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await productRepository.CreateProduct(productRequest);
            return Ok("Producto registra con exito");
        }
        [HttpPatch]
        [Route("UpdateProduct/{ProductId}")]
        public async Task<IActionResult> UpdateProduct([FromQuery] int ProductId, [FromBody] UpdateProduct productRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await productRepository.UpdateProduct(ProductId, productRequest);

            return Ok("Producto actualizado con éxito");
        }

        [HttpDelete]
        [Route("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProduct([FromQuery] int id)
        {
            await productRepository.DeleteProductAsync(id);

            return Ok("Producto eliminado con éxito");
        }
    }
}
