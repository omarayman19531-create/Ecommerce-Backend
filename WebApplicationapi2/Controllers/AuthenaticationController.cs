using ecommerce.application.dto.Identity;
using ecommerce.application.servies.interfacee.Authantication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.Tasks;

namespace WebApplicationapi2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenaticationController : ControllerBase
    {
        IAuthentacionServies authentacionServies;
        public AuthenaticationController(IAuthentacionServies _authentacionServies)
        {
            authentacionServies=_authentacionServies;
        }
        [HttpPost("add")]
        public async Task<IActionResult> createuser(CreateUser user)
        {
         var result=await  authentacionServies.CreateUser(user);
            return result.Success ? Ok(result) : BadRequest(result);
        }
        [HttpPost("login")]
        [EnableRateLimiting("retelimte1")]
        public async Task<IActionResult> loginuser(LoginUser user)
        {
            var result = await authentacionServies.LoginUser(user);
            return result.success ? Ok(result) : BadRequest(result);
        }
        [HttpGet("refreshtoken")]
        [EnableRateLimiting("retelimte1")]

        public async Task<IActionResult> revivetoken(string refreshtoken)
        {
            var result = await authentacionServies.ReviveToken(refreshtoken);
            return result.success ? Ok(result) : BadRequest(result);
        }
        [HttpGet("get")]
        public async Task<IActionResult> getclaims(string token)
        {
            var result = await authentacionServies.getclaims(token);
            return Ok(result);
        }
        [HttpGet("forget")]
        [EnableRateLimiting("retelimte1")]

        public async Task<IActionResult> forgetpassowerd(string gemail)

        {
            var x=await authentacionServies.rsetpassowerd(gemail);
            return Ok(x);
        }
        [HttpGet("token")]
        [EnableRateLimiting("retelimte1")]

        public async Task<IActionResult> checktoken( string token)
        {
            var result = await authentacionServies.checktoken(token);
            if(result==false)
            {
                return BadRequest();
            }
            return Ok( new { token, result });
           
           
        }
        [HttpPut("setnewpass")]
        [EnableRateLimiting("retelimte1")]

        public async Task <IActionResult> setnewpassowerd(ResetPasswordRequest resetPassword)
        {

            var result =await authentacionServies.checktoken(resetPassword.Token);
            if (result == false)
            {
                return BadRequest();
            }
            var res = await authentacionServies.updatepassowerd(resetPassword);
            if(res==null)
            {
                return BadRequest();    
            }
            return Ok(res);




        }
   
    }
}
