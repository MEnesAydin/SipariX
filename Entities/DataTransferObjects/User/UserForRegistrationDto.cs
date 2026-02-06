using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects.User;

public record UserForRegistrationDto
{
    [Required(ErrorMessage = ("İsim alanı gerekli"))]
    public string Name { get; init; }
    [Required(ErrorMessage = ("soyisim alanı gerekli"))]
    public string LastName { get; init; }
    [Required(ErrorMessage = ("Kullanıcı adı alanı gerekli"))]
    public string UserName { get; init; }
    [Required(ErrorMessage = ("Şifre alanı gerekli"))]
    public string Password { get; init; }
    [Required(ErrorMessage = "Telefon numarası alanı gerekli")]
    public string PhoneNumber { get; init; }   
    [Required(ErrorMessage = ("Rol alanı gereklidir"))]
    public List<string> Roles { get; init; }
}