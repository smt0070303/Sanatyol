using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sanatyol.Models; // Veritabanı modellerini kullanabilmek için

namespace Sanatyol.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Proje başlarken veritabanı bağlantısını sisteme tanıtıyoruz
        public DiscountController(AppDbContext context)
        {
            _context = context;
        }

        // 1. GÖREV: İndirim Kodu Oluşturma
        // Ürün sayfasında "Grup İndirimi Başlat" deyince burası çalışır
        [HttpPost("yarat")]
        public async Task<IActionResult> CreateCode([FromBody] int productId)
        {
            // 1. Önce bu ürün gerçekten var mı kontrol et
            var product = await _context.Products.FindAsync(productId);

            if (product == null)
            {
                // Eğer ürün yoksa hata mesajı dön, program çökmesin
                return BadRequest($"Hata: {productId} ID'li bir ürün veritabanında bulunamadı!");
            }

            // 2. Ürün varsa koda devam et
            string code = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();

            var newDiscount = new GroupDiscount
            {
                ProductId = productId,
                DiscountCode = code,
                IsCompleted = false,
                ExpiryDate = DateTime.Now.AddHours(48)
            };

            _context.GroupDiscounts.Add(newDiscount);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Başarılı!", YourCode = code });
        }

        // 2. GÖREV: Koda Katılma
        // Arkadaşı kodu girdiğinde burası çalışır
        [HttpPost("join")]
        public async Task<IActionResult> JoinCode([FromBody] string code)
        {
            // Kodu veritabanında ara
            var discount = await _context.GroupDiscounts
                .FirstOrDefaultAsync(d => d.DiscountCode == code);

            if (discount == null)
                return NotFound("Böyle bir kod bulunamadı.");

            if (discount.IsCompleted = true) ;
                return BadRequest("Bu kod zaten kullanılmış.");

            if (DateTime.Now > discount.ExpiryDate)
                return BadRequest("Kodun süresi dolmuş.");

            // Her şey tamamsa indirimi onayla
            discount.IsCompleted = true;
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Tebrikler! İndirim her iki hesap için aktif edildi." });
        }
    }
}
