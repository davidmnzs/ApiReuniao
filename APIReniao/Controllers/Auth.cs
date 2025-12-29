using APIReniao.models;
using APIReniao.PoolDb;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using static BCrypt.Net.BCrypt;

namespace APIReniao.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class Auth : ControllerBase
    {
        private const int WorkHash = 12;
        private readonly AppDbContext _appDbContext;
        public Auth (AppDbContext appDbContext)
        {
            _appDbContext = appDbContext; 
        }


        [Route("register")]
        [HttpPost]
        public async Task<IActionResult> RegisterUser(models.User user)
        {

            var password = user.HashPass;
            var hashPass = HashPassword(password, WorkHash);
            user.HashPass = hashPass;

            var registerUser = await _appDbContext.Users.AddAsync(user);
            await _appDbContext.SaveChangesAsync();
            Console.WriteLine(registerUser);
            return Ok();
        }

        [Route("login")]
        [HttpPost]
        public async Task<IActionResult> LoginUser([FromBody] LoginUser userDet)
        {
            var loginUser = await _appDbContext.Users.FirstOrDefaultAsync( u => u.Email == userDet.Email);
            if (loginUser == null)
            {
                return Unauthorized("Credenciais Invalidas");
            }
            if(loginUser.HashPass != userDet.Password)
            {
                return Unauthorized("Credenciais Invalidas");
            }
            return Ok(new
            {
                loginUser.Name,
                loginUser.Email
            });
        }
    }
}
