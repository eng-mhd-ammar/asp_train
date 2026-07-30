using Common.Responses;

public interface IProductService
{
    Task<ApiResponse<List<ProductResponseDto>>> GetProducts(PaginationParams pagination,  ProductFilterParams filters);

    Task<ApiResponse<ProductResponseDto>?> GetById(int id);

    Task<ProductResponseDto> Create(ProductCreateDto dto);

    Task<bool> Update(int id, UpdateProductDto dto);

    Task<bool> Delete(int id);

    Task<bool> ForceDelete(int id);

    Task<bool> Restore(int id);
}