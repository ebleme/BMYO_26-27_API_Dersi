using ECommerce.Data;
using ECommerce.DTOs;
using ECommerce.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagsController : ControllerBase
    {

        AppDataContext db;

        public TagsController(AppDataContext _db)
        {
            this.db = _db;
        }


        [HttpPost]
        public async Task<IActionResult> Insert (TagDTO dto)
        {
            if (dto.Name.Trim() == string.Empty)
                return BadRequest();

            Tag tag = new Tag() { Name = dto.Name };

            await db.Tags.AddAsync(tag);
            await db.SaveChangesAsync();

            return Ok(tag);
        }
    }
}
