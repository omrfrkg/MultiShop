using Microsoft.AspNetCore.Mvc;
using MultiShop.Catalog.Dtos.ProductDetailDtos;
using MultiShop.Catalog.Services.ProductDetailServices;

namespace MultiShop.Catalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductDetailsController : ControllerBase
    {
        private readonly IProductDetailService _productDetailService;
        public ProductDetailsController(IProductDetailService productDetailService)
        {
            _productDetailService = productDetailService;
        }

        [HttpGet]
        public async Task<IActionResult> ProductDetailList()
        {
            var productDetails = await _productDetailService.GetAllProductDetailAsync();
            if (productDetails == null)
            {
                return NotFound("No product details found.");
            }
            return Ok(productDetails);
        }

        [HttpGet("GetProductDetailById/{id}")]
        public async Task<IActionResult> GetProductDetailById(string id)
        {
            var productDetail = await _productDetailService.GetProductDetailByIdAsync(id);
            if (productDetail == null)
            {
                return NotFound($"Product detail with ID {id} not found.");
            }
            return Ok(productDetail);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductDetail(CreateProductDetailDto createProductDetailDto)
        {
            await _productDetailService.CreateProductDetailAsync(createProductDetailDto);
            return Ok("Ürün Detay Ekleme İşlemi Başarılı!");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProductDetail(UpdateProductDetailDto updateProductDetailDto)
        {
            await _productDetailService.UpdateProductDetailAsync(updateProductDetailDto);
            return Ok("Ürün Detay Güncelleme İşlemi Başarılı!");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProductDetail(string id)
        {
            var productDetail = _productDetailService.GetProductDetailByIdAsync(id).Result;
            if (productDetail == null)
            {
                return NotFound($"Product detail with ID {id} not found.");
            }
            _productDetailService.DeleteProductDetailAsync(id);
            return Ok("Ürün Detay Silme İşlemi Başarılı!");
        }
    }
}
