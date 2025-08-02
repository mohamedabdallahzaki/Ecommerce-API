using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models.BasketModule;
using ServiceAbstraction;
using Shared.DataTransferObject.basketDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class BasketService(IBasketRepository basketRepository,IMapper mapper) : IBasketService
    {
        public async Task<BasketDTO> CreateOrUpdateBasketAsync(BasketDTO basket)
        {
            var Basket = mapper.Map<BasketDTO, CustomerBasket>(basket);
             var res = await basketRepository.CreateOrUpdateBasketAsync(Basket);
            if (res is not null)
                return await GetBasketAsync(basket.Id);
            else
                throw new Exception("Cannot Found It Know Try Latter");
        }

        public async Task<bool> DeleteBasketAsync(string key)
        {
            return await basketRepository.DeleteBasketAsync(key);
        }

        public async Task<BasketDTO> GetBasketAsync(string key)
        {
            var basket = await basketRepository.GetCustomerBasketAysnc(key);
              if(basket != null)
            return mapper.Map<CustomerBasket,BasketDTO>(basket);
              else 
                throw new NotFoundBasket(key);
        }
    }
}
