using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models;
using DomainLayer.Models.IdentityModule;
using DomainLayer.Models.OrderModule;
using Service.Specifications;
using ServiceAbstraction;
using Shared;
using Shared.OrderDTo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class OrderService(IMapper _mapper, IBasketRepository _basketRepository , IUnitOfWork unitOfWork) : IOrderService
    {
        public async Task<OrderToReturnDTO> CreateOrder(OrderDTO orderDTO, string Email)
        {
         
            var Address = _mapper.Map<AddressDto, OrderAddress>(orderDTO.Address);

            // Get Basket 
            var BasketItem = await _basketRepository.GetCustomerBasketAysnc(orderDTO.BasketId) ?? throw new NotFoundBasket(orderDTO.BasketId);
            ArgumentNullException.ThrowIfNullOrEmpty(BasketItem.paymentIntendId);

            var OrderRepo =  unitOfWork.GetRepository<Order, Guid>();
            var spec = new OrderItentSpecifications(BasketItem.paymentIntendId);
            var ExistingOrder = await OrderRepo.GetByIdAsync(spec);
            if(ExistingOrder is not null)
            {
                OrderRepo.Delete(ExistingOrder);
            }
            // order List Tp Add to Order
            List<OrderItem> orderItems = new List<OrderItem>();

            var Repo =  unitOfWork.GetRepository<Product, int>();
            foreach ( var item in  BasketItem.BasketItems)
            {
                var Product = await Repo.GetByIdAsync(item.Id) ?? throw new NotFoundProductExceptions(item.Id);

                OrderItem orderItem = new OrderItem()
                {
                    product = new ProductItemOrder() { ProductId = Product.Id, ProductName = Product.Name , ProductUrl = Product.PictureUrl?? ""},
                    quantity = item.Quantity,
                    price = Product.Price


                    
                };

                orderItems.Add(orderItem);


            }

            // Get  DeliveryMethod 

            var DeliveryMethod = await unitOfWork.GetRepository<DeliveryMethod,int>().GetByIdAsync(orderDTO.DeliveryId)??
                throw new NotFoundDeliveryMethod(orderDTO.DeliveryId);


            var SubTotal = orderItems.Sum(o => o.quantity * o.price);

            Order order = new Order(Email, SubTotal, Address, orderItems, DeliveryMethod,BasketItem.paymentIntendId);

            await unitOfWork.GetRepository<Order,Guid>().AddAsync(order);
            await unitOfWork.SaveChangeAsync();

            return _mapper.Map<Order, OrderToReturnDTO>(order);

            
        }

        public async Task<IEnumerable<DeliveryMethodDTo>> GetDeliveryMethodsAsync()
        {
            var DeliveryMethodToReturn = await unitOfWork.GetRepository<DeliveryMethod, int>().GetAllAsync();
            return _mapper.Map<IEnumerable <DeliveryMethod>, IEnumerable< DeliveryMethodDTo>>(DeliveryMethodToReturn);
        }

        public async Task<IEnumerable<OrderToReturnDTO>> GetAllOrdesAsync(string Email)
        {
            var spec = new OrderSpectifications(Email);

            var orders = await unitOfWork.GetRepository<Order, Guid>().GetAllAsync(spec);

            return _mapper.Map<IEnumerable<OrderToReturnDTO>>(orders);
        }

        public async Task<OrderToReturnDTO> GetOrderByIdAsync(Guid OrderId)
        {
            var spec = new OrderSpectifications(OrderId);
            var order = await unitOfWork.GetRepository<Order, Guid>().GetByIdAsync(spec);

            return _mapper.Map<OrderToReturnDTO>(order);
        }
    }
} 
