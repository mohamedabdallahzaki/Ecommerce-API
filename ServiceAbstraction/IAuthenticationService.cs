using Shared;
using Shared.IdentityDTo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IAuthenticationService
    {
        // Login Service

        Task<UserDTO> LoginAsync(LogionDTo logionD);

        // Register service

        Task<UserDTO> RegisterAsync(RegisterDTO registerDTO);

        Task<bool> CheckEmailAsync(string email);

        Task<UserDTO> GetCurrentUserAsync(string email);

        Task<AddressDto> GetCurrentAddressDTo(string email);

        Task<AddressDto> UpdateCurrentAddressDTo(string email , AddressDto addressDto);
    }
}
