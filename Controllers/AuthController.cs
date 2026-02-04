using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using products_back.Services;
using products_back.dtos;
using System.Runtime.CompilerServices;



namespace products_back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;


        public AuthController(AuthService authService)

        {
            _authService = authService;
           
        }



      
        [HttpPost("signup")]
        public IActionResult Signup(SignupRequest request)
        {
            try
            {
                return Ok(_authService.Signup(request.Username, request.Password));
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);

            }
       
    }

        [HttpPost("Signin")]
        public IActionResult SignIn([FromBody] LoginRequest request)
        {

            try
            {
                return Ok(_authService.Signin(request.Username, request.Password));
            }
            catch (Exception ex)
            {
                return Unauthorized(ex.Message);

            }
        }
            
    }
    

}

