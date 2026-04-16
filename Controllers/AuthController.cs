using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using MeuBackend.Data;
using MeuBackend.Services;

namespace MeuBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly AuthService _authService;

    public AuthController(AppDbContext context, AuthService authService)
    {
        _context = context;
        _authService = authService;
    }

    public class LoginRequest
    {
        [Required(ErrorMessage = "Email e obrigatorio")]
        [EmailAddress(ErrorMessage = "Email invalido")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Senha e obrigatoria")]
        [MinLength(8, ErrorMessage = "Senha deve ter no minimo 8 caracteres")]
        public string Senha { get; set; } = "";
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user == null || !_authService.VerifyPassword(request.Senha, user.PasswordHash))
            return Unauthorized("Email ou senha inválidos");

        var token = _authService.GenerateToken(user);
        return Ok(new { token });
    }
}