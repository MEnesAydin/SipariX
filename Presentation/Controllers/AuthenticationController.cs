using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;
using Entities.DataTransferObjects.Token;
using Entities.DataTransferObjects.User;
using Entities.Exceptions;
using Microsoft.AspNetCore.Authorization;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IServiceManager _service;
        public AuthenticationController(IServiceManager service)
        {
            _service = service;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> RegisterUser([FromBody] UserForRegistrationDto userForRegistrationDto)
        {
            var result = await _service
                .AuthenticationService
                .RegisterUser(userForRegistrationDto);

            if(!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.TryAddModelError(error.Code, error.Description);
                }
                return BadRequest(ModelState);
            }

            return StatusCode(201);
        }
        
        [HttpPost]
        public async Task<IActionResult> Authenticate([FromBody] UserForAuthenticationDto user)
        {
            if (!await _service.AuthenticationService.ValidateUser(user))
                return Unauthorized(); 
            var tokenDto = await _service
                .AuthenticationService
                .CreateToken(populateExp: true);

            return Ok(tokenDto);
        }
        
        [HttpPost]
        public async Task<IActionResult> Refresh([FromBody] TokenDto tokenDto)
        {
            var tokenDtoToReturn = await _service
                .AuthenticationService
                .RefreshToken(tokenDto);
            return Ok(tokenDtoToReturn);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var usersDto = await _service
                .AuthenticationService
                .GetAllUsers();

            return Ok(usersDto);
        }
        [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(string id)
        {
            var usersDto = await _service
                .AuthenticationService
                .GetUserById(id);

            return Ok(usersDto);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> UpdateUserRoles([FromBody] UpdateUserRolesDto updateUserRolesDto)
        {
            await _service.AuthenticationService.UpdateUserRoles(updateUserRolesDto.UserId, updateUserRolesDto.Roles);
            return Ok();
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser([FromRoute] string id, [FromBody] UserDtoForUpdate userDto)
        {
            await _service.AuthenticationService.UpdateUser(id,userDto);
            return Ok();
        }
        [Authorize]
        [HttpPut]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null)
                throw new UnauthorizedAccessException();
            await _service
                .AuthenticationService
                .ChangePassword(userId, changePasswordDto);
            
            return Ok("şifre başarıyla değiştirildi");
        }
        
        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> ForcedChangePassword([FromBody] ForcedChangePasswordDto changePasswordDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null)
                throw new UnauthorizedAccessException();
            await _service
                .AuthenticationService
                .ForcedChangePassword(changePasswordDto);
            
            return Ok("şifre başarıyla değiştirildi");
        }
        
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            if (id is null)
                throw new BadRequestException("kullanıcı adı boş olamaz");
            await _service
                .AuthenticationService
                .DeleteUser(id);
            
            return Ok("şifre başarıyla değiştirildi");
        }
        
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("kullanıcı bulunamadı");
            
            await _service.AuthenticationService.Logout(userId);
            return Ok("Çıkış başarılı");
        }
    }
}