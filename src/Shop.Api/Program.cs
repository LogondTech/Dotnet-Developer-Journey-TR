using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Shop.Api;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<ShopDb>(o=>o.UseSqlite(builder.Configuration.GetConnectionString("Shop") ?? "Data Source=shop.db"));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddAuthorization(o=>o.AddPolicy("write",p=>p.RequireRole("Admin")));
builder.Services.AddScoped<ProductService>();
var app=builder.Build();
app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
if(app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    if(builder.Configuration.GetValue("Demo:EnsureCreated",true))
    {
        using var scope=app.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<ShopDb>().Database.EnsureCreatedAsync();
    }
}
app.MapHealthChecks("/health");
var products=app.MapGroup("/products");
products.MapGet("",async (ProductService service,int? page,CancellationToken ct)=>
    await service.ListAsync(Math.Clamp(page??1,1,1000),ct));
products.MapGet("/{id:int}",async Task<IResult> (int id,ProductService service,CancellationToken ct)=>
    await service.FindAsync(id,ct) is {} p ? Results.Ok(p) : Results.NotFound());
products.MapPost("",async Task<IResult> (ProductInput input,ProductService service,CancellationToken ct)=>{
    if(Validate(input) is {} errors) return Results.ValidationProblem(errors);
    var p=await service.CreateAsync(input,ct);
    return Results.Created($"/products/{p.Id}",p);
}).RequireAuthorization("write");
products.MapPut("/{id:int}",async Task<IResult> (int id,ProductInput input,ProductService service,CancellationToken ct)=>{
    if(Validate(input) is {} errors) return Results.ValidationProblem(errors);
    return await service.UpdateAsync(id,input,ct) ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization("write");
products.MapDelete("/{id:int}",async Task<IResult> (int id,ProductService service,CancellationToken ct)=>
    await service.DeleteAsync(id,ct) ? Results.NoContent() : Results.NotFound()).RequireAuthorization("write");
app.Run();
static Dictionary<string,string[]>? Validate(ProductInput input)
{
    var errors=new Dictionary<string,string[]>();
    if(string.IsNullOrWhiteSpace(input.Name)||input.Name.Length>120) errors["name"]=["1-120 karakter"];
    if(input.PriceInKurus is <0 or >100_000_000) errors["priceInKurus"]=["Geçersiz fiyat"];
    if(input.Stock is <0 or >1_000_000) errors["stock"]=["Geçersiz stok"];
    return errors.Count>0?errors:null;
}
public partial class Program { }
