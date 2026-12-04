using Microsoft.EntityFrameworkCore;
namespace Shop.Api;
public sealed class Product
{
    public int Id {get;set;}
    public string Name {get;set;}="";
    public int PriceInKurus {get;set;}
    public int Stock {get;set;}
}
public sealed class ShopDb(DbContextOptions<ShopDb> options):DbContext(options)
{
    public DbSet<Product> Products=>Set<Product>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Product>().Property(p=>p.Name).HasMaxLength(120).IsRequired();
        model.Entity<Product>().HasIndex(p=>p.Name);
        model.Entity<Product>().ToTable(t=>{
            t.HasCheckConstraint("CK_Product_Stock","Stock >= 0");
            t.HasCheckConstraint("CK_Product_Price","PriceInKurus >= 0");
        });
    }
}
public sealed record ProductInput(string Name,int PriceInKurus,int Stock);
public sealed record ProductDto(int Id,string Name,int PriceInKurus,int Stock);
