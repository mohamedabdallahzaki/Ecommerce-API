using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ServiceManger (IUnitOfWork unitOfWork , IMapper mapper, IBasketRepository basketRepository , UserManager<ApplicationUser> userManager, IConfiguration configuration) : IServiceManger
    {
        private readonly Lazy<IProductService> _productService = new Lazy<IProductService>(() => new ProductService(unitOfWork , mapper));
        public IProductService productService => _productService.Value;

        private readonly Lazy<IBasketService> _basketService = new Lazy<IBasketService>(() => new BasketService(basketRepository, mapper));

        private readonly Lazy<IOrderService> _orderService = new Lazy<IOrderService>(() => new OrderService(mapper, basketRepository, unitOfWork));
        public IBasketService basketService => _basketService.Value;

        private readonly Lazy<IAuthenticationService> _authenticationService = new Lazy<IAuthenticationService>(() => new AuthenticationSerivce(userManager,configuration,mapper));
        public IAuthenticationService authenticationService => _authenticationService.Value;

        public IOrderService orderService => _orderService.Value;

        private readonly Lazy<IPaymentService> _paymentService = new Lazy<IPaymentService>(() => new PaymentService(configuration,basketRepository ,unitOfWork,mapper));

        public IPaymentService PaymentService => _paymentService.Value;
    }
}
