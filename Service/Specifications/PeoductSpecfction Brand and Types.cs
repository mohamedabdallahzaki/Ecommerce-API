using DomainLayer.Models;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
     class ProductSpecificationBrandingTypes:BaseSpecifications<Product , int>
    {
        public ProductSpecificationBrandingTypes(QueryParameters query):base( p => (!query.BrandId.HasValue || query.BrandId == p.BrandId) && (!query.TypeId.HasValue || query.TypeId == p.TypeId))
        {
            AddIclude(p => p.productType);
            AddIclude(p => p.productBrand);



            switch (query.sorting)
            {
                case SortingType.NameAsc:
                    AddOrderByAsc(p=>p.Name);
                    break;
                case SortingType.NameDes:
                    AddOrderByAsc(p => p.Name);
                    break;
                case SortingType.PriceDesc:
                    AddOrderByDesc(p => p.Price);
                    break;
                case SortingType.PriceAsc:
                    AddOrderByAsc(p => p.Price);
                    break;

                default:
                    break;


            }

            ApplyPaginated(query.PageSize, query.PageIndex);
         
        }

        public ProductSpecificationBrandingTypes(int id) : base(p=> p.Id == id)
        {
            AddIclude(p => p.productType);
            AddIclude(p => p.productBrand);

        }
    }
}
