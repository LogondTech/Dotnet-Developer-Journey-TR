using Microsoft.EntityFrameworkCore;
namespace Shop.Api;
public sealed class ProductService(ShopDb db)
{
    public Task<List<ProductDto>> ListAsync(int page,CancellationToken ct) =>
        db.Products.AsNoTracking().OrderBy(x=>x.Id).Skip((page-1)*20).Take(20)
            .Select(x=>new ProductDto(x.Id,x.Name,x.PriceInKurus,x.Stock)).ToListAsync(ct);
    public Task<ProductDto?> FindAsync(int id,CancellationToken ct)=>
        db.Products.AsNoTracking().Where(x=>x.Id==id)
            .Select(x=>new ProductDto(x.Id,x.Name,x.PriceInKurus,x.Stock)).FirstOrDefaultAsync(ct);
    public async Task<ProductDto> CreateAsync(ProductInput input,CancellationToken ct)
    {
        var p=new Product{Name=input.Name.Trim(),PriceInKurus=input.PriceInKurus,Stock=input.Stock};
        db.Products.Add(p);
        await db.SaveChangesAsync(ct);
        return new(p.Id,p.Name,p.PriceInKurus,p.Stock);
    }
    public async Task<bool> UpdateAsync(int id,ProductInput input,CancellationToken ct)
    {
        var p=await db.Products.FindAsync(new object[]{id},ct);
        if(p is null)return false;
        p.Name=input.Name.Trim();p.PriceInKurus=input.PriceInKurus;p.Stock=input.Stock;
        await db.SaveChangesAsync(ct);return true;
    }
    public async Task<bool> DeleteAsync(int id,CancellationToken ct)=>
        await db.Products.Where(x=>x.Id==id).ExecuteDeleteAsync(ct)>0;
}
