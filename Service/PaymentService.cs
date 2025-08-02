using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models.OrderModule;
using Microsoft.Extensions.Configuration;
using ServiceAbstraction;
using Shared.DataTransferObject.basketDTO;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Product = DomainLayer.Models.Product;
namespace Service
{
    public class PaymentService(IConfiguration configuration , IBasketRepository basketRepository, IUnitOfWork unitOfWork , IMapper _mapper) : IPaymentService
    {
        public async Task<BasketDTO> CreateOrUpdatePaymentAsync(string BasketId)
        {
            StripeConfiguration.ApiKey = configuration["StripeSecret:ApiKey"];

            var Basket = await basketRepository.GetCustomerBasketAysnc(BasketId) ?? throw new NotFoundBasket(BasketId);

            var ProductRepo = unitOfWork.GetRepository<Product, int>();

            foreach (var item in Basket.BasketItems)
            {
                var product = await ProductRepo.GetByIdAsync(item.Id) ?? throw new NotFoundProductExceptions(item.Id);

                item.Price = product.Price;
               
            }

            ArgumentNullException.ThrowIfNull(Basket.deliveryMethodId);

            var DeliveryCost = await unitOfWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(Basket.deliveryMethodId.Value)??
                throw new NotFoundDeliveryMethod(Basket.deliveryMethodId.Value);

            Basket.ShippingPrice = DeliveryCost.Price;

            var Amount = (long)(Basket.BasketItems.Sum(b => b.Quantity * b.Price) + DeliveryCost.Price ) * 100;

            var PaymentService = new PaymentIntentService();

            /// create
            if(Basket.paymentIntendId is null)
            {
                var Options = new PaymentIntentCreateOptions()
                {
                    Amount = Amount,
                    Currency ="USD",
                    PaymentMethodTypes = ["card"]
                };
                var paymentIntent = await PaymentService.CreateAsync(Options);
                Basket.paymentIntendId = paymentIntent.Id;
            }
            else
            {
                var Options = new PaymentIntentUpdateOptions()
                {
                    Amount = Amount
                };

                await PaymentService.UpdateAsync(Basket.paymentIntendId, Options);
            }


            await basketRepository.CreateOrUpdateBasketAsync(Basket);

            return _mapper.Map<BasketDTO>(Basket);
        }
    }
}
