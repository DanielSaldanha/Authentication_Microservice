using Authentication_Microservice.Data;
using Authentication_Microservice.Model;
using Authentication_Microservice.TokenPaste;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Authentication_Microservice.Controllers
{
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AuthController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("GerarToken")]
        public async Task<ActionResult> auth([FromBody] Params parametros)
        {
            var user = await _context.Cadastro.FirstOrDefaultAsync(u => u.nome == parametros.username);
            if(user == null || string.IsNullOrEmpty(user.senhas) ||
            !BCrypt.Net.BCrypt.Verify(parametros.password, user.senhas))
            {
                return BadRequest("usuario inválido");
            }
            var token = CreateToken.generateToken(user.nome ?? "");
            return Ok(new { token });
        }
    }
    public class Params
    {
        public string? username { get; set; }
        public string? password { get; set; }
    }

}
