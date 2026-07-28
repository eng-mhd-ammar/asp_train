using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(
    ModelBuilder builder)
    {
        builder.Entity<Product>().HasQueryFilter(x=>!x.IsDeleted);
    }
}