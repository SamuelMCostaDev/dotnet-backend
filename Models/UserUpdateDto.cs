using System.ComponentModel.DataAnnotations;

namespace MeuBackend.Models;

public class UserUpdateDto
{
    [Required(ErrorMessage = "Nome e obrigatorio")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Email e obrigatorio")]
    [EmailAddress(ErrorMessage = "Email invalido")]
    public string Email { get; set; } = "";
}