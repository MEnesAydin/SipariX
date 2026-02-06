namespace Entities.DataTransferObjects.User;

public class UpdateUserRolesDto
{
    public string UserId { get; set; }
    public List<string> Roles { get; set; }
}