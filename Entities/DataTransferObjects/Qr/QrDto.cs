namespace Entities.DataTransferObjects.Qr;

public class QrDto
{
    public int Id { get; set; }
    public Guid SecurityKey { get; set; }
    public DateTimeOffset ExpiryDate { get; set; }
}