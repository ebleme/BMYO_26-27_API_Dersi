using ECommerce.Data;
using ECommerce.DTOs;
using ECommerce.Helpers;
using ECommerce.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Eventing.Reader;

namespace ECommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        // Kayıt ve Giriş Sign Up ve Sign In

        AppDataContext db;
        public AuthController(AppDataContext _db)
        {
            db = _db;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            User user = new User();
            user.Email = dto.Email;
            user.Name = dto.Name;

            PasswordHasher hasher = new PasswordHasher();
            var saltBytes = hasher.GenerateSalt();
            user.Salt = Convert.ToBase64String(saltBytes);
            user.Hash = hasher.Hash(dto.Password, saltBytes);

            user.Password = " ";

            db.Users.Add(user);
            await db.SaveChangesAsync();

            return Ok();
        }


        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            if (dto.Email.Trim() == string.Empty || dto.Password.Trim() == string.Empty)
            {
                return BadRequest();
            }

            var user = db.Users.Where(p => p.Email == dto.Email).SingleOrDefault();
            if (user == null) {
                return BadRequest("email hatalı");
            }
        
            PasswordHasher hasher = new PasswordHasher();
            bool isSuccess = hasher.Verify(dto.Password, user.Hash, user.Salt);

            if (!isSuccess) 
                return BadRequest("Kullanıcı bilgielri hatalı");
            else
                return Ok("Başarılı");

        }

    }
}
