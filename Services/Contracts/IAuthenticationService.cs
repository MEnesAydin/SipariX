using Microsoft.AspNetCore.Identity;
using Entities.DataTransferObjects.Token;
using Entities.DataTransferObjects.User;

namespace Services.Contracts
{
    public interface IAuthenticationService
    {
        Task<IdentityResult> RegisterUser(UserForRegistrationDto userForRegistrationDto);
        Task<bool> ValidateUser(UserForAuthenticationDto userForAuthDto);
        Task<TokenDto> CreateToken(bool populateExp);
        Task<TokenDto> RefreshToken(TokenDto tokenDto);
        Task<List<UserDto>> GetAllUsers();
        Task<UserDto> GetUserById(string id);
        Task UpdateUserRoles(string userId, List<string> roles);
        Task<IdentityResult> ChangePassword(string userId, ChangePasswordDto changePasswordDto);
        Task<IdentityResult> ForcedChangePassword(ForcedChangePasswordDto changePasswordDto);
        Task DeleteUser(string userId);
        Task UpdateUser(string userId, UserDtoForUpdate userDto);
        Task Logout(string userId);
    }
}