using ServiceAbstraction;
using Microsoft.AspNetCore.Mvc;
using Shared.DataTransferObject;
using System.Threading.Tasks;
using Shared;
using Microsoft.AspNetCore.Authorization;
using Service.AttributeCache;

namespace Presentation
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController(IServiceManger serviceManger): ControllerBase
    {
        [HttpGet]
        [Cache]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll([FromQuery]QueryParameters query)
        {
            var Products = await serviceManger.productService.GetAllProductsAsync(query);

            return Ok(Products);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            var product = await serviceManger.productService.GetProductById(id);
            return Ok(product);
        }

        [HttpGet("types")]

        public async Task<ActionResult<IEnumerable<TypeDto>>> GetTypes()
        {
            var Types = await serviceManger.productService.GetTypesAsync();
            return Ok(Types);
        }

        [HttpGet("brands")]

        public async Task<ActionResult<BrandDto>> GetBrands()
        {
            var Brands  = await serviceManger.productService.GetBrandsAsync();

            return Ok(Brands);
        }
    }
}
