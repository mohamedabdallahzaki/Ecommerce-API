using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.OrderDTo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrderController(IServiceManger _serviceManger):ControllerBase
    {
     
        [HttpPost]
         public async Task<ActionResult<OrderToReturnDTO>> CreateOrder (OrderDTO orderDTO)
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);

            return await _serviceManger.orderService.CreateOrder(orderDTO, Email!);
        }
        [AllowAnonymous]
        [HttpGet("DeliveryMethods")]
        public async Task<ActionResult<IEnumerable<DeliveryMethodDTo>>> GetDeliveryMethod()
        {
            var deliveryMethod = await  _serviceManger.orderService.GetDeliveryMethodsAsync();

            return Ok(deliveryMethod);

             
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerator<OrderToReturnDTO>>> GetOrderByEmail(string Email)
        {
            var Orders = await _serviceManger.orderService.GetAllOrdesAsync(Email);

            return Ok(Orders);
        }

        [HttpGet("{id:Guid}")]
        public async Task<ActionResult<OrderToReturnDTO>> GetOrderById(Guid id)
        {
            var order = await _serviceManger.orderService.GetOrderByIdAsync(id);

            return Ok(order);
        }



    }
}
