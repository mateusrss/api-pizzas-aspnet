using WebApplication1.Models;
using WebApplication1.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;


namespace WebApplication1.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class ContaController : ControllerBase
    {
        [HttpPost]
        public IActionResult Login([FromBody] LoginModel login)
        {
            if (login.Login == "admin" && login.Password =="admin")
            {
                var token = GerarTokenJWT();
                return Ok(new { token});
            }

            return BadRequest(new { mensagem = "Credencias invalidas. Por favor, verifique seu nome de usuario e senha"});
            
        }
        private string GerarTokenJWT()
        {
            string Chavesecreta = "52a9fdd3-ff34-4ac0-b1bb-ff981a6f4f5b";
            var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Chavesecreta));
            var credencial = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);
            
            var claims = new[]
            {
                new Claim("login", "admin"),
                new Claim("nome", "Administrador do sistema")
            };

            var token = new JwtSecurityToken(
                issuer:"Api_Pizza",
                audience:"Your_Application",
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: credencial

            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
