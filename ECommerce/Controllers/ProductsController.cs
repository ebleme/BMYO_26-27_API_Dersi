using ECommerce.Data;
using ECommerce.DTOs;
using ECommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Bu Attribute gelen isteklerde
                // token olma zorunluluğunu belirtir.
    public class ProductsController : ControllerBase
    {

        AppDataContext db;
        public ProductsController(AppDataContext _db)
        {
            this.db = _db;
        }

        [HttpGet]
        [Authorize(Roles = "Admin, User")]
        public async Task<IActionResult> GetAll()
        {
            var list = await db.Products.
                Where(p => p.IsActive).ToListAsync();
            return Ok(list);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("GetLowStockAdmin/{maxStock:int}")]
        public async Task<IActionResult> GetLowStockAdmin(int maxStock)
        {
            var list = await db.Products.
                Where(p => p.Stock <= maxStock).ToListAsync();
            return Ok(list);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Insert(ProductInsertDTO dto)
        {
            if (dto == null)
                return BadRequest();
            if (string.IsNullOrEmpty(dto.Name.Trim()))
                return BadRequest();

            Product product = new Product()
            {
                Name = dto.Name,
                Description = dto.Description == null ? "" : dto.Description,
                Price = dto.Price,
                Stock = dto.Stock
            };

            var category = await db.Categories.FindAsync(dto.CategoryId);
            if (category == null)
                return BadRequest();

            product.Category = category;

            await db.Products.AddAsync(product);
            await db.SaveChangesAsync();
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> Update(int id,
            Product product)
        {
            if (product == null)
                return BadRequest();
            if (product.Id <= 0)
                return BadRequest();
            if (string.IsNullOrEmpty(product.Name.Trim()))
                return BadRequest();

            var productToUpdate = await db.Products.FindAsync(product.Id);
            productToUpdate.Name = product.Name;
            productToUpdate.IsActive = product.IsActive;
            productToUpdate.Price = product.Price;
            productToUpdate.Stock = product.Stock;
            productToUpdate.Description = product.Description;

            db.Entry(productToUpdate).State = EntityState.Modified;
            await db.SaveChangesAsync();

            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest();

            var productToUpdate = await db.Products.FindAsync(id);
            productToUpdate.IsActive = false;

            db.Entry(productToUpdate).State = EntityState.Modified;
            await db.SaveChangesAsync();

            return Ok();
        }

        [HttpPut("SellProduct/{quantity:int}")]
        public async Task<IActionResult> SellProduct(int id, int quantity)
        {
            if (id <= 0)
                return BadRequest();

            var productToUpdate = await db.Products.FindAsync(id);

            if (productToUpdate == null || productToUpdate.Stock < quantity)
                return BadRequest();

            productToUpdate.Stock -= quantity;

            db.Entry(productToUpdate).State = EntityState.Modified;
            await db.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("URITestStockAdmin")]
        public async Task<IActionResult> GetURITestStockAdmin([FromQuery] int maxStock, int lowStock)
        {
            var list = await db.Products.
                Where(p => p.Stock <= maxStock).ToListAsync();
            return Ok(list);
        }


        [HttpPost("AddTagToProduct")]
        public async Task<IActionResult> AddTagToProduct(int productId, int tagId)
        {
            if (productId <= 0 || tagId <= 0)
            {
                return BadRequest();
            }

            var product = await db.Products
                .Include(p => p.Tags) // Inner join 
                .FirstOrDefaultAsync(p => p.Id == productId);
            if (product == null)
                return BadRequest();

            var tag = await db.Tags.FindAsync(tagId);
            if (tag == null)
                return BadRequest();

            if (product.Tags.Any(t => t.Id == tagId))
                return BadRequest("Bu etiket ürüne zaten eklenmiş.");

            product.Tags.Add(tag);

            //db.Entry(product).State = EntityState.Modified;
            await db.SaveChangesAsync();

            return Ok(product);
        }
    }
}
