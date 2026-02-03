using Microsoft.AspNetCore.Mvc;
using products_back.Models;
using products_back.DataSimulation;
using products_back.dtos;
using products_back.Config;
using System.Linq;
using System.Runtime.CompilerServices;



namespace products_back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class AuthController : ControllerBase
    {
        private readonly ProductDataSimulation _Context;
        private readonly JwtHelper _jwtHelper;


        public AuthController(ProductDataSimulation Context, JwtHelper jwtHelper)
        {
            _Context = Context;
            _jwtHelper = jwtHelper;
        }

        // post : api/auth/signup
        [HttpPost("signup")]
        public IActionResult Signup([FromBody] SignupRequest request)
        {
            if (_Context.Users.Any(u => u.Username == request.Username))
            {
                return BadRequest("Username already exists");
            }
            var user = new User
            {
                Username = request.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword((request.Password)),
                Role = "Admin"
            };
            _Context.Users.Add(user);
            _Context.SaveChanges();

            return Ok("User created successfully");
       
    }

        [HttpPost("Signin")]
        public IActionResult SignIn([FromBody] LoginRequest request)
        {
            var user = _Context.Users.FirstOrDefault(u => u.Username == request.Username);
            if (user == null)
                return Unauthorized("Invalid username or password");



            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return Unauthorized("Invalid username or password");


            var token = _jwtHelper.GenerateToken(user.Username, user.Role);

            return Ok(token);
        }
            
    }
    

}

