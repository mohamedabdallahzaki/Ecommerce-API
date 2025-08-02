using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models.BasketModule
{
    public class CustomerBasket
    {
        public string Id { get; set; } = default!;

        public ICollection<BasketItem> BasketItems { get; set; } = [];


        public string? clientSecret { get; set; }

        public string? paymentIntendId { get; set; }

        public int? deliveryMethodId { get; set; }

        public decimal? ShippingPrice { get; set; }
    }
}
