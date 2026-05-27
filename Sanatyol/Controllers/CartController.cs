using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sanatyol.Models;

namespace Sanatyol.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        // GÖREV: İndirimli Fiyatı Hesapla
        [HttpGet("calculate-price")]
        public async Task<IActionResult> CalculatePrice(int productId, string? discountCode)
        {
            // 1. Ürünü veritabanından bul
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return NotFound("Ürün bulunamadı.");

            decimal originalPrice = product.Price; // SQL'de Price null olabilir demiştin
            decimal finalPrice = originalPrice;
            string message = "İndirim uygulanmadı.";

            // 2. Eğer bir kod girilmişse kontrol et
            if (!string.IsNullOrEmpty(discountCode))
            {
                var discount = await _context.GroupDiscounts
                    .FirstOrDefaultAsync(d => d.DiscountCode == discountCode && d.ProductId == productId);

                // 3. Kod geçerli mi ve grup tamamlanmış mı? (IsCompleted == true)
                if (discount != null && discount.IsCompleted == true)
                {
                    finalPrice = originalPrice * 0.85m; // %15 İndirim yap
                    message = "Tebrikler! Grup indirimi (%15) uygulandı.";
                }
                else if (discount != null && discount.IsCompleted == false)
                {
                    message = "Bu kodun indirimi henüz aktif değil. Arkadaşının katılması bekleniyor.";
                }
            }

            return Ok(new
            {
                OriginalPrice = originalPrice,
                FinalPrice = finalPrice,
                Status = message
            });
        }
    }
}

