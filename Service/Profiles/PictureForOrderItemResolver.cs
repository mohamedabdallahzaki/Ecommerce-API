using AutoMapper;
using DomainLayer.Models.OrderModule;
using Microsoft.Extensions.Configuration;
using Shared.OrderDTo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Profiles
{
    public class PictureForOrderItemResolver : IValueResolver<OrderItem, OrderItemDTO, string>
    {
        private readonly IConfiguration _configuration;
        public PictureForOrderItemResolver( IConfiguration _configuration)
        {
            this._configuration = _configuration;
        }

       

        public string Resolve(OrderItem source, OrderItemDTO destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.product.ProductUrl))
            {
                return null!;
            }
            else
            {
                var BaseUrl = _configuration.GetSection("Url")["BaseUrl"];
                var pictureUrl = $"{BaseUrl}{source.product.ProductUrl}";
                return pictureUrl;
            }

        }
    }
}
