using ECommerce.Data;
using ECommerce.DTOs;
using ECommerce.Helpers;
using ECommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        // Kayıt ve Giriş Sign Up ve Sign In
        // Dependency Injection
        private readonly AppDataContext db;
        private readonly IPasswordHasher ph;
        private readonly JwtTokenHelper jwtHelper;
        public AuthController(AppDataContext _db, 
            IPasswordHasher _ph ,
            JwtTokenHelper _jwtTokenHelper)
        {
            db = _db;
            ph = _ph;
            jwtHelper = _jwtTokenHelper;
        }

        [AllowAnonymous]
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            User user = new User();
            user.Email = dto.Email;
            user.Name = dto.Name;
            user.Role = "User";

            var saltBytes = ph.GenerateSalt();
            user.Salt = Convert.ToBase64String(saltBytes);
            user.Hash = ph.Hash(dto.Password, saltBytes);

            user.Password = " ";

            db.Users.Add(user);
            await db.SaveChangesAsync();

            return Ok();
        }

        [AllowAnonymous]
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
        
            bool isSuccess = ph.Verify(dto.Password, user.Hash, user.Salt);

            if (!isSuccess) 
                return BadRequest("Kullanıcı bilgielri hatalı");
            else
            {
                // Token üret ve döndür
              string jwtToken =  
                    jwtHelper.GenerateToken(user.Id, user.Email, user.Role);
                return Ok(jwtToken);
            
            }

        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{role}")]
        public async Task<IActionResult> ChangeRole(int id, string role = "User")
        {
            if (id <= 0 || (role != "User" && role != "Admin"))
                return BadRequest();

            var user = await db.Users.FindAsync(id);
            if (user == null)
                return BadRequest();

            user.Role = role;

            db.Entry(user).State = EntityState.Modified;
            await db.SaveChangesAsync();

            return Ok();
        }
    }
}
