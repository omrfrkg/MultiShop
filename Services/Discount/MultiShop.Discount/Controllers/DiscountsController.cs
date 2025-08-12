using Microsoft.AspNetCore.Mvc;
using MultiShop.Discount.Dtos;
using MultiShop.Discount.Services;

namespace MultiShop.Discount.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountsController : ControllerBase
    {
        private readonly IDiscountService _discountService;
        public DiscountsController(IDiscountService discountService)
        {
            _discountService = discountService;
        }

        [HttpGet]
        public async Task<IActionResult> CouponList()
        {
            var result = await _discountService.GetAllDiscountCouponAsync();
            return Ok(result);
        }

        [HttpGet("GetCoupon/{id}")]
        public async Task<IActionResult> GetCoupon(int id)
        {
            var result = await _discountService.GetDiscountCouponByIdAsync(id);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCoupon(CreateDiscountCouponDto createCouponDto)
        {
            if (createCouponDto == null)
            {
                return BadRequest("Invalid coupon data.");
            }
            await _discountService.CreateDiscountCouponAsync(createCouponDto);
            return Ok("Kupon Başarıyla Oluşturuldu!");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCoupon(UpdateDiscountCouponDto updateCouponDto)
        {
            if (updateCouponDto == null)
            {
                return BadRequest("Invalid coupon data.");
            }
            await _discountService.UpdateDiscountCouponAsync(updateCouponDto);
            return Ok("Kupon Başarıyla Güncellendi!");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCoupon(int id)
        {
            var coupon = await _discountService.GetDiscountCouponByIdAsync(id);
            if (coupon == null)
            {
                return NotFound();
            }
            await _discountService.DeleteDiscountCouponAsync(id);
            return Ok("Kupon Başarıyla Silindi!");
        }
    }
}
