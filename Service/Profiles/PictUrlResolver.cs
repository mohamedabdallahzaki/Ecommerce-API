using AutoMapper;
using DomainLayer.Models;
using Microsoft.Extensions.Configuration;
using Shared.DataTransferObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Profiles
{
    public class PictUrlResolver(IConfiguration _configuration) : IValueResolver<Product, ProductDto, string>
    {
        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.PictureUrl))
            {
                return null!;
            }
            else
            {
                var BaseUrl = _configuration.GetSection("Url")["BaseUrl"];
                var pictureUrl = $"{BaseUrl}{source.PictureUrl}";
                return pictureUrl;
            }
        }
    }
}
