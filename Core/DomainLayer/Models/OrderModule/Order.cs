using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models.OrderModule
{
    public class Order : BaseEntity<Guid>
    {
        public Order()
        {
            
        }
        public Order(string userEmail, decimal subTotal, OrderAddress address, ICollection<OrderItem> items, DeliveryMethod deliveryMethod, string paymentIntentId)
        {
            UserEmail = userEmail;
            SubTotal = subTotal;
            Address = address;
            Items = items;
            DeliveryMethod = deliveryMethod;
            this.paymentIntentId = paymentIntentId;
        }
        public string UserEmail { get; set; } = default!;

        public decimal SubTotal { get; set;  }

        public OrderAddress Address { get; set; } = default!;

        public ICollection<OrderItem> Items = [];


        public DeliveryMethod DeliveryMethod { get; set; } = default!;

        public int DeliveryMethodId {  get; set; } // Fk


        public Status OrderStatus { get; set; }

        public decimal GetTotal() => SubTotal+ DeliveryMethod.Price;
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;

        public string paymentIntentId;
    }
}
