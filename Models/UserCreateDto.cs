using System.ComponentModel.DataAnnotations;

namespace MeuBackend.Models;

public class UserCreateDto
{
    [Required(ErrorMessage = "Nome e obrigatorio")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Email e obrigatorio")]
    [EmailAddress(ErrorMessage = "Email invalido")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Senha e obrigatoria")]
    [MinLength(8, ErrorMessage = "Senha deve ter no minimo 8 caracteres")]
    public string Senha { get; set; } = "";
}