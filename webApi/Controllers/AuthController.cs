using Microsoft.AspNetCore.Mvc;
using webApi.Application.Servicos;

namespace webApi.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : Controller
    {
        [HttpPost]
        public IActionResult Auth(string username, string password)
        {
            if (username == "juan" && password ==  "123456")
            {
                var token = TokenServico.GenerateToken(new Domain.Models.Funcionario());
                return Ok(token);
            }

            return BadRequest("Username or Password invalid");
        }
    }
}
