var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
var app = builder.Build();
app.UseExceptionHandler();
app.MapGet("/health", () => Results.Ok(new {status="ok"}));
app.MapGet("/products", () => new[] {new Product(1,"Kitap",120m),new Product(2,"Kalem",20m)});
app.MapGet("/products/{id:int}", IResult (int id) => id == 1 ? Results.Ok(new Product(1,"Kitap",120m)) : Results.NotFound());
app.MapPost("/quote", IResult (QuoteRequest req) =>
    req.Price < 0 || req.Quantity <= 0 || req.Quantity > 1000 || req.Price > 1000000m
    ? Results.BadRequest(new {error="Geçersiz fiyat veya adet"})
    : Results.Ok(new {total=req.Price*req.Quantity}));
app.Run();
record Product(int Id,string Name,decimal Price);
record QuoteRequest(decimal Price,int Quantity);
