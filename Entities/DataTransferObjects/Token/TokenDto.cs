namespace Entities.DataTransferObjects.Token;

public record TokenDto
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; init; }
}
    