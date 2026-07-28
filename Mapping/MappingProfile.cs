using AutoMapper;


public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ProductCreateDto, Product>();

        CreateMap<Product, ProductResponseDto>();

        CreateMap<UpdateProductDto, Product>();
    }
}