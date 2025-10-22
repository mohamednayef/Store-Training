using AutoMapper;
using Store.G01.Domain.Entities.Products;
using Store.G01.Shared.Dtos.Products;

namespace Store.G01.Services.Mapping.Products;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductResponse>()
            .ForMember(d => d.Brand, o => o.MapFrom(src => src.Brand.Name))
            .ForMember(d => d.Type, o => o.MapFrom(src => src.Type.Name));

        CreateMap<ProductBrand, BrandTypeResponse>();
        CreateMap<ProductType, BrandTypeResponse>();
    }
}