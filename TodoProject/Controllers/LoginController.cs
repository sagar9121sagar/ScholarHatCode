using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Todoproject.Services.Contracts;
using Todoproject.Services.Uitls;

namespace TodoProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LoginController : ControllerBase
    {
        private readonly TokenGenerator _tokenGenerator;
        private readonly IUserService _userService ;
        public LoginController(TokenGenerator tokenGenerator,
            IUserService userService) 
        {
            _userService= userService;
            _tokenGenerator = tokenGenerator;
        }


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ValidateUser(string userName,string password)
        {
            var userDetails = await _userService.GetUser(userName, password);
            //go to generate token attribute  AND PASS UserresponceModel so we can pass userdetails below
                var securityToken = _tokenGenerator.GenerateToken(userDetails);
                return Ok(securityToken);
            /*
             * Token is generated with this method and 
             * we need to tell .net that we are using which type of token 
             * in program.cs add builder.servioce.AddAuthentication(JwtBearer token )
             */
        }

    }
}
