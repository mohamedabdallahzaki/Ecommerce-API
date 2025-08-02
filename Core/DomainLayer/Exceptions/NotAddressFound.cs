using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Exceptions
{
    public class NotAddressFound(string userName) : NotFoundExceptions($"NotFound Address to user has name{userName}")
    {
    }
}
