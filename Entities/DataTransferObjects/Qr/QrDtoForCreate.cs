using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects.Qr;

public class QrDtoForCreate
{
    [Required(ErrorMessage = "Adisyon alanı girilmelidir.")]
    public int AdditionId { get; set; }
    [Required(ErrorMessage = "Masa alanı girilmelidir.")]
    public int TableId { get; set; }
    public DateTimeOffset ExpiryDate { get; set; } = DateTimeOffset.UtcNow;
}