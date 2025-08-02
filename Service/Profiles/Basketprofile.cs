using AutoMapper;
using DomainLayer.Models.BasketModule;
using Shared.DataTransferObject.basketDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Profiles
{
    public class Basketprofile:Profile
    {
        public Basketprofile()
        {
            CreateMap<CustomerBasket, BasketDTO>().ReverseMap();
            CreateMap<BasketItem, BasketItemDTO>().ReverseMap();

        }
    }
}
