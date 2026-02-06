using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects.User;

public record UserForAuthenticationDto
{
    [Required(ErrorMessage = "Kullanıcı adı gereklidir.")]
    public string? UserName { get; init; }
    [Required(ErrorMessage = "Şifre gereklidir.")]
    public string? Password { get; init; }
}