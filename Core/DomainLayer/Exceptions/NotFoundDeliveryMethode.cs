using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Exceptions
{
    public class NotFoundDeliveryMethod(int Id):NotFoundExceptions($"The DeliveryMethod With Id{Id} Not Found")
    {
    }
}
