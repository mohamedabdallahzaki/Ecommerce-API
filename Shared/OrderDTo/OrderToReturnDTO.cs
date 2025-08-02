using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.OrderDTo
{
    public class OrderToReturnDTO
    {
        public Guid Id  { get; set; }

        public DateTimeOffset OrderDate { get; set; }

        public string OrderStatus { get; set; } = default!;

        public AddressDto Address { get; set; } = default!;

        public string DeliveryMethod { get; set; } = default!;

        public int DeliveryMethodId { get; set; } // Fk

        public ICollection<OrderItemDTO> Items = [];

        public decimal SubTotal { get; set; }

        public decimal Total { get; set; }
    }
}
