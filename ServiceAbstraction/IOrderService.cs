using Shared.OrderDTo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IOrderService
    {
        Task<OrderToReturnDTO> CreateOrder(OrderDTO orderDTO , string Email);
        Task<IEnumerable<OrderToReturnDTO>> GetAllOrdesAsync(string Email);

        Task<OrderToReturnDTO> GetOrderByIdAsync(Guid OrderId);
        Task<IEnumerable<DeliveryMethodDTo>> GetDeliveryMethodsAsync();
    }
}
