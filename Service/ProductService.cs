using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models;
using Service.Specifications;
using ServiceAbstraction;
using Shared;
using Shared.DataTransferObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ProductService(IUnitOfWork unitOfWork , IMapper  _mapper) : IProductService
    {
        public async Task<ProductResult<ProductDto>> GetAllProductsAsync(QueryParameters query)

        {
            var specifiction = new ProductSpecificationBrandingTypes(query);
            var repo = unitOfWork.GetRepository<Product, int>();
            var products = await repo.GetAllAsync(specifiction);
            var ProductsDto = _mapper.Map<IEnumerable<Product> , IEnumerable<ProductDto>>(products);
            ProductCount productCount = new ProductCount(query);
            var TotalCount = await repo.GetCountOfProduct(productCount);
            return new ProductResult<ProductDto>(query.PageIndex, ProductsDto.Count(), TotalCount, ProductsDto);



        }

        public async Task<IEnumerable<BrandDto>> GetBrandsAsync()
        {
           var Repo = unitOfWork.GetRepository<ProductBrand, int>();
            var Brands = await Repo.GetAllAsync();
            var BrandsDto = _mapper.Map<IEnumerable<ProductBrand>, IEnumerable<BrandDto>> (Brands);
            return BrandsDto;

        }

        public async Task<ProductDto> GetProductById(int Id)
        {
            var specifiction = new ProductSpecificationBrandingTypes(Id);
            var product = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(specifiction);
            if(product is null)
            {
                throw new NotFoundProductExceptions(Id);
            }
            var ProductDto = _mapper.Map<Product, ProductDto>(product);
            return ProductDto;
        }

        public async Task<IEnumerable<TypeDto>> GetTypesAsync()
        {
            
            var Types = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync();

            return _mapper.Map<IEnumerable<ProductType>, IEnumerable<TypeDto>>(Types);
        }
    }
}
