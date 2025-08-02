using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared;
using Shared.IdentityDTo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticationController(IServiceManger serviceManger):ControllerBase
    {
        [HttpPost("Login")]
        public async Task<ActionResult<UserDTO>> Login(LogionDTo logionDTo)
        {
            var user = await serviceManger.authenticationService.LoginAsync(logionDTo);
            return Ok(user);
        }
        [HttpPost("Register")]
        
        public async Task<ActionResult<UserDTO>> Register (RegisterDTO registerDTO)
        {
            var user = await serviceManger.authenticationService.RegisterAsync(registerDTO);
            return Ok(user);
        }

        [HttpGet("CheckEmail")]

        public async Task<ActionResult<bool>> CheckEmail (string email)
        {
            var res = await serviceManger.authenticationService.CheckEmailAsync(email);
            return Ok(res);
        }
        [Authorize]
        [HttpGet("GetCurrentUse")]

        public async Task<ActionResult<UserDTO>> GetCurrentUser()
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);

            var user = await serviceManger.authenticationService.GetCurrentUserAsync(Email!);

            return Ok(user);

        }
        [Authorize]
        [HttpGet("GetCurrentUseAddress")]

        public async Task<ActionResult<AddressDto>> GetCurrentUseAddress()
        {
            var Email = User.FindFirstValue(ClaimValueTypes.Email);
            var Address = await serviceManger.authenticationService.GetCurrentAddressDTo(Email!);
            return Ok(Address);

        }

        [Authorize]
        [HttpGet("updateCurrentUseAddress")]

        public async Task<ActionResult<AddressDto>> UpdateCurrentUseAddress(AddressDto addressDto)
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var UpdateAddress = await serviceManger.authenticationService.UpdateCurrentAddressDTo(Email!, addressDto);
            return Ok(UpdateAddress);

        }

    }
}
