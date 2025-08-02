using DomainLayer.Models.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    internal class OrderSpectifications : BaseSpecifications<Order, Guid>
    {
        public OrderSpectifications(string Email) : base(o => o.UserEmail == Email)
        {
            AddIclude(o => o.Items);
            AddIclude(o => o.DeliveryMethod);
            AddOrderByDesc(o => o.OrderDate);
        }
        public OrderSpectifications(Guid Id) : base(o => o.Id == Id)
        {
            AddIclude(o => o.Items);
            AddIclude(o => o.DeliveryMethod);
        }
    }
}
