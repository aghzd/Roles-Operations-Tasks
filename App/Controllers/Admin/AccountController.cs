using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Service.DTOs;
using Service.Services.Interfaces;
namespace App.Controllers.Admin
{
    [Route("api/admin/[controller]/[action]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _accountService.GetUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById([FromRoute] string id)
        {
            var users = await _accountService.GetUserByIdAsync(id);
            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoles()
        {
            await _accountService.CreateRoleAsync();
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetRoles()
        {
            var users = await _accountService.GetRolesAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoleById([FromRoute] string id)
        {
            var role = await _accountService.GetRoleByIdAsync(id);
            return Ok(role);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteUser([FromQuery] string id)
        {
            await _accountService.DeleteUserAsync(id);
            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> AddRoleToUser([FromBody] UserRoleDto request)
        {
            var result = await _accountService.AddRoleToUserAsync(request);
            if (!result.IsSuccess) 
                return BadRequest(result);

            return CreatedAtAction(nameof(AddRoleToUser),result);  
        }

        [HttpDelete]
        public async Task<IActionResult> RemoveRoleToUser([FromBody] UserRoleDto request)
        {
            var result = await _accountService.RemoveRoleFromUser(request);
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}