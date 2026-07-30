using Microsoft.EntityFrameworkCore;

public class ProductSpecification
{
    public IQueryable<Product> Apply(
        IQueryable<Product> query,
        ProductFilterParams filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(x =>
                EF.Functions.Like(x.Name, $"%{filter.Search}%"));

        if (filter.MinPrice.HasValue)
            query = query.Where(x =>
                x.Price >= filter.MinPrice);

        if (filter.MaxPrice.HasValue)
            query = query.Where(x =>
                x.Price <= filter.MaxPrice);

        return query;
    }
}