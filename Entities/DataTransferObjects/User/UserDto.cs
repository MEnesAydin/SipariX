namespace Entities.DataTransferObjects.User;

public class UserDto
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string LastName { get; set; }
    public string Username { get; set; }
    public List<string> Roles { get; set; }
    public string PhoneNumber { get; set; }
}