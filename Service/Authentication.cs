using AutoMapper;
using DomainLayer.Exceptions;
using DomainLayer.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ServiceAbstraction;
using Shared;
using Shared.IdentityDTo;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class AuthenticationSerivce(UserManager<ApplicationUser> userManager, IConfiguration configuration, IMapper mapper) : IAuthenticationService
    {
        public async Task<bool> CheckEmailAsync(string email)
        {
            var user = await userManager.FindByEmailAsync(email);

            return user is not null;
        }

        public async Task<AddressDto> GetCurrentAddressDTo(string email)
        {
            var User = await userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Email == email) ?? throw new NotFoundUser(email);

            if(User.Address is not null)
            {
              return  mapper.Map<Address, AddressDto>(User.Address);
            }
            else
            {
                throw new NotAddressFound(User.UserName);
            }
        }

        public async Task<UserDTO> GetCurrentUserAsync(string email)
        {
            var user = await userManager.FindByEmailAsync(email)?? throw new NotFoundUser(email);

            return new UserDTO { DisplayName = user.DisplayName, Email = user.Email, Token = await CreateTokenAsync(user) };
           
        }
        public async Task<AddressDto> UpdateCurrentAddressDTo(string email, AddressDto addressDto)
        {
            var user = await userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Email == email) ?? throw new NotFoundUser(email);
            
            if(user.Address is not null)
            {
                user.Address.FristName = addressDto.FristName;
                user.Address.LastName = addressDto.LastName;
                user.Address.City = addressDto.City;
                user.Address.Country = addressDto.Country;
                user.Address.Street = addressDto.Street;
            }
            else
            {
                user.Address = mapper.Map<AddressDto, Address>(addressDto);


            }

            await userManager.UpdateAsync(user);

            return mapper.Map<AddressDto>(user.Address);

        }

        public async Task<UserDTO> LoginAsync(LogionDTo logionD)
        {
            var user = await userManager.FindByEmailAsync(logionD.Email)
                ?? throw new NotFoundUser(logionD.Email);

            var isPasswordValid = await userManager.CheckPasswordAsync(user, logionD.Password);

            if (!isPasswordValid)
                throw new UnauthorizedException();

            return new UserDTO
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = await CreateTokenAsync(user)
            };
        }


        public async Task<UserDTO> RegisterAsync(RegisterDTO registerDTO)
        {
            var user = new ApplicationUser()
            {
                DisplayName = registerDTO.DisplayName,
                Email = registerDTO.Email,
                UserName = registerDTO.UsrName,
                PhoneNumber = registerDTO.PhoneNumber

            };

            var result = await userManager.CreateAsync(user,registerDTO.Password);
            if(result.Succeeded)
            {
                return new UserDTO
                {
                    DisplayName = user.DisplayName,
                    Email = user.Email,
                    Token =  await CreateTokenAsync(user)
                };
            }
            else
            {
                var Errors = result.Errors.Select(e => e.Description).ToList();
                throw new BadRequestExpception(Errors);
            }
        }


        private async Task<string> CreateTokenAsync(ApplicationUser user)
        {
            var Claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Email,user.Email!),
                new Claim (ClaimTypes.Name,user.UserName!),
                new Claim (ClaimTypes.NameIdentifier, user.Id!)
            };

            var Roles = await userManager.GetRolesAsync(user);
            foreach (var role in Roles)
                Claims.Add(new Claim(ClaimTypes.Role, role)); ;

            var Secertkey = configuration.GetSection("JwtOptions")["SecertKey"];
            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secertkey));

            var Creds = new SigningCredentials(Key,SecurityAlgorithms.HmacSha256);

            var Token = new JwtSecurityToken(
                issuer: configuration.GetSection("JWtOptions")["Issuer"],
                audience: configuration.GetSection("JWtOptions")["Audience"],
                claims:Claims,
                expires:DateTime.UtcNow.AddHours(1),
                signingCredentials:Creds

                );


            return new JwtSecurityTokenHandler().WriteToken(Token);
            
                
            


        }
    }
}
