using Microsoft.EntityFrameworkCore;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;
    private readonly ProductSpecification _specification;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
        _specification = new ProductSpecification();
    }

    public async Task<(List<Product>, int)> GetAll(
    PaginationParams pagination,
    ProductFilterParams filters)
{

    IQueryable<Product> query =
        _context.Products
        .IgnoreQueryFilters()
        .AsQueryable();


    query = _specification.Apply(
        query,
        filters
    );


    var totalItems =
        await query.CountAsync();


    if(pagination.Paginate)
    {
        query = query
            .Skip(
                (pagination.Page - 1)
                * pagination.PageSize
            )
            .Take(
                pagination.PageSize
            );
    }


    var products =
        await query.ToListAsync();


    return (
        products,
        totalItems
    );
}

    public async Task<Product?> GetById(int id)
    {
        return await _context.Products.FindAsync(id);
    }

    public async Task Add(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
    }

    public void SoftDelete(Product product)
    {
        product.IsDeleted = true;
        product.DeletedAt = DateTime.UtcNow;
    }

    public void ForceDelete(Product product)
    {
        _context.Products.Remove(product);
    }

    public async Task Save()
    {
        await _context.SaveChangesAsync();
    }

    public async Task Restore(Product product)
    {
        product.IsDeleted = false;
        product.DeletedAt = null;
        await _context.SaveChangesAsync();
    }

    public async Task<Product?> GetByIdIncludingDeleted(int id)
    {
        return await _context.Products
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}