using DomainLayer.Models;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
     class ProductCount:BaseSpecifications<Product,int>
    {
        public ProductCount(QueryParameters query):base(p => (!query.BrandId.HasValue || query.BrandId == p.BrandId) && (!query.TypeId.HasValue || query.TypeId == p.TypeId))
        {
            
        }
    }
}
