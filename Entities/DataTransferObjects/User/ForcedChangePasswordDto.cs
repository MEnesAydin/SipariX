using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects.User;

public class ForcedChangePasswordDto
{
    [Required(ErrorMessage = "Kullanıcı id boş bırakılamaz.")]
    public string UserId { get; set; }
    [Required(ErrorMessage = "Yeni şifre boş bırakılamaz")]
    public string NewPassword { get; set; }
}