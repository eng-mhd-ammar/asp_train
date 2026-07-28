using AutoMapper;
using Common.Responses;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;
    private readonly IFileService _fileService;
    
    public ProductService(
        IProductRepository repository,
        IMapper mapper, IFileService fileService)
    {
        _repository = repository;
        _mapper = mapper;
        _fileService = fileService;
    }

    public async Task<ApiResponse<List<ProductResponseDto>>> GetProducts(
    PaginationParams pagination)
    {

        var (products, totalItems) = await _repository.GetAll(pagination);

        var data = _mapper.Map<List<ProductResponseDto>>(products);

        var meta =
            new PaginationMeta(
                pagination.Page,
                pagination.PageSize,
                totalItems
            );

        return new ApiResponse<List<ProductResponseDto>>(
            true,
            "Products retrieved successfully",
            data,
            meta
        );
    }

    public async Task<ApiResponse<ProductResponseDto>?> GetById(int id)
    {
        var product = await _repository.GetById(id);

        if (product == null)
            return null;

        var data = _mapper.Map<ProductResponseDto>(product);

        return new ApiResponse<ProductResponseDto>(
            true,
            "Product retrieved successfully",
            data,
            null
        );
    }

    public async Task<ProductResponseDto> Create(ProductCreateDto dto)
    {
        var product = _mapper.Map<Product>(dto);

        if(dto.Image != null)
        {
            product.ImageUrl =
                await _fileService.UploadAsync(
                    dto.Image,
                    "products"
                );
        }
        await _repository.Add(product);
        await _repository.Save();
        return _mapper.Map<ProductResponseDto>(product);
    }

    public async Task<bool> Update(int id, UpdateProductDto dto)
    {
        var product = await _repository.GetById(id);

        if (product == null)
            return false;

        _mapper.Map(dto, product);

        if(dto.Image != null)
        {
            if(!string.IsNullOrEmpty(product.ImageUrl))
            {
                _fileService.Delete(product.ImageUrl);
            }

            product.ImageUrl =
                await _fileService.UploadAsync(
                    dto.Image,
                    "products"
                );
        }


        await _repository.Save();

        return true;
    }

    public async Task<bool> Delete(int id)
    {
        var product = await _repository.GetById(id);

        if (product == null)
            return false;

        _repository.SoftDelete(product);

        await _repository.Save();

        return true;
    }

    public async Task<bool> ForceDelete(int id)
    {
        var product =
            await _repository.GetByIdIncludingDeleted(id);

        if(product == null)
            return false;

        if(!string.IsNullOrEmpty(product.ImageUrl))
        {
            _fileService.Delete(product.ImageUrl);
        }

        _repository.ForceDelete(product);

        await _repository.Save();

        return true;
    }

    public async Task<bool> Restore(int id)
    {
        var product =
            await _repository.GetByIdIncludingDeleted(id);

        if (product == null)
            return false;

        product.IsDeleted = false;

        product.DeletedAt = null;

        await _repository.Save();

        return true;
    }
}