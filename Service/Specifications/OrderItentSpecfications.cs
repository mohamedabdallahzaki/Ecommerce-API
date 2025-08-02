using DomainLayer.Models.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    internal class OrderItentSpecifications:BaseSpecifications<Order,Guid>
    {
        public OrderItentSpecifications(string paymentIntentId):base(o => o.paymentIntentId == paymentIntentId)
        {
            
        }
    }
}
