using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sanatyol.Models;

namespace Sanatyol.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Constructor: Veritabanı bağlantısını içeri alıyoruz
        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        // 1. ARAMA FONKSİYONU: E-ticaret sitemiz için ürün arama
        [HttpGet("search")]
        public async Task<IActionResult> SearchProducts(string? query, int? categoryId)
        {
            var products = _context.Products.AsQueryable();

            if (!string.IsNullOrEmpty(query))
            {
                // Başlıkta veya Sanatçı adında arama yap
                products = products.Where(p => p.Title.Contains(query) || p.ArtistName.Contains(query));
            }

            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoryId == categoryId);
            }

            return Ok(await products.ToListAsync());
        }

        // 2. TÜM ÜRÜNLERİ LİSTELEME: Ana sayfa için
        [HttpGet("all")]
        public async Task<IActionResult> GetAllProducts()
        {
            return Ok(await _context.Products.ToListAsync());
        }
    }
}