using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObject.basketDTO
{
    public class BasketDTO
    {
        public string Id {  get; set; }

        public ICollection<BasketItemDTO> BasketItems { get; set; } = [];

        public string? clientSecret { get; set;} 

        public string? paymentIntendId { get; set; }

        public int? deliveryMethodId { get; set; }

        public decimal? ShippingPrice { get; set; }
    }
}
