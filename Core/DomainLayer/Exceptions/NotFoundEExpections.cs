using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Exceptions
{
    public sealed class NotFoundProductExceptions(int id):NotFoundExceptions($"The product with {id} not found")
    {
    }
}
