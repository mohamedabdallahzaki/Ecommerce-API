using Shared;
using Shared.DataTransferObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IProductService
    {
        Task<ProductResult<ProductDto>> GetAllProductsAsync(QueryParameters query);

        Task<ProductDto> GetProductById(int Id);

        Task<IEnumerable<BrandDto>> GetBrandsAsync();

        Task<IEnumerable<TypeDto>> GetTypesAsync();




    }
}
