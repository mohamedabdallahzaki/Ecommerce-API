using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Exceptions
{
    public class BadRequestExpception(List<String> Erros):Exception("Validation Falied")
    {
        public List<string> Erros { get; set; } = Erros;
    }
}
