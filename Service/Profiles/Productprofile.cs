using AutoMapper;
using DomainLayer.Models;
using Microsoft.Extensions.Options;
using Shared.DataTransferObject;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Profiles
{
    public class ProductProfile:Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductDto>()
                .ForMember(dist => dist.BrandName, Options => Options.MapFrom(src => src.productBrand.Name))
                .ForMember(dist => dist.TypeName, Options => Options.MapFrom(src => src.productType.Name))
                .ForMember(dist => dist.PictureUrl, Options => Options.MapFrom<PictUrlResolver>()).ReverseMap();

            CreateMap<ProductBrand, BrandDto>();
            CreateMap<ProductType, TypeDto>();

       }         
    }
}
