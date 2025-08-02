using AutoMapper;
using DomainLayer.Models.IdentityModule;
using DomainLayer.Models.OrderModule;
using Shared;
using Shared.OrderDTo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Profiles
{
    public class OrderProfile:Profile
    {
        public OrderProfile()
        {
            CreateMap<AddressDto, OrderAddress>().ReverseMap();
            CreateMap<Order, OrderToReturnDTO>()
                .ForMember(D => D.DeliveryMethod, O => O.MapFrom(S => S.DeliveryMethod.ShortName));

            CreateMap<OrderItem, OrderItemDTO>()
                .ForMember(D => D.ProductName, O => O.MapFrom(S => S.product.ProductName))
                .ForMember(D => D.ProductIUrl, O => O.MapFrom<PictureForOrderItemResolver>());

            CreateMap<DeliveryMethod, DeliveryMethodDTo>();
        }
    }
}
