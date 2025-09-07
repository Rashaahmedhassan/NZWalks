using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NZwalks.api.Models.DTO;
using NZwalks.api.Repositories;

namespace NZwalks.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly ITokenRepository tokenRepository;

        public AuthController(UserManager<IdentityUser> userManager , ITokenRepository tokenRepository)
        {
            this.userManager = userManager;
            this.tokenRepository = tokenRepository;
        }

        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
        {

            var identityuser = new IdentityUser
            {
                UserName = registerRequestDto.UserName,
                Email = registerRequestDto.UserName
            };

            var identityresult = await userManager.CreateAsync(identityuser, registerRequestDto.Password);

            if (identityresult.Succeeded)
            {
                //assign Role to this user
                if (registerRequestDto.Roles != null && registerRequestDto.Roles.Any())
                {
                    identityresult = await userManager.AddToRolesAsync(identityuser, registerRequestDto.Roles);

                    if (identityresult.Succeeded)
                    {
                        return Ok("User was Registered! please login.");
                    }
                }
            }
            return BadRequest("something went wrong!");

        }


        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
        {
            var user = await userManager.FindByEmailAsync(loginRequestDto.UserName);

            if(user !=null)
            {
             var checkpasswordresult= await userManager.CheckPasswordAsync(user, loginRequestDto.Password);

                if(checkpasswordresult)
                {
                    //get user roles
                   var roles= await userManager.GetRolesAsync(user);
                    if (roles != null)
                    {
                        //create token
                      var jwttoken=  tokenRepository.CreateJWTToken(user, roles.ToList());

                        var response = new LoginResponseDto
                        {
                            JWTtoken = jwttoken,
                        };
                        return Ok(response);
                    }
                }

            }

            return BadRequest("Username or Password incorrect");
        }
    }
}
