public interface IProductRepository
{
    Task<(List<Product>, int)> GetAll(PaginationParams pagination, ProductFilterParams filters);

    Task<Product?> GetById(int id);

    Task<Product?> GetByIdIncludingDeleted(int id);

    Task Add(Product product);

    void Update(Product product);

    void SoftDelete(Product product);

    void ForceDelete(Product product);

    Task Save();
}