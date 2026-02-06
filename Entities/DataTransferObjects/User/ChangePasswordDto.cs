using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects.User;

public class ChangePasswordDto
{
    [Required(ErrorMessage = "Eski şifre boş bırakılamaz")]
    public string CurrentPassword { get; set; }

    [Required(ErrorMessage = "Yeni şifre boş bırakılamaz")]
    public string NewPassword { get; set; }

    [Compare("NewPassword", ErrorMessage = "Yeni şifre ile şifre doğrulama uyuşmuyor")]
    public string ConfirmNewPassword { get; set; }
}