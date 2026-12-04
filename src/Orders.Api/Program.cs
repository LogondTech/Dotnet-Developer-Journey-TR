var builder=WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient("inventory",c=>{
    c.BaseAddress=new Uri(builder.Configuration["InventoryUrl"] ?? "http://localhost:5051");
    c.Timeout=TimeSpan.FromSeconds(3);
});
var app=builder.Build();
app.MapGet("/availability/{id:int}", async Task<IResult> (int id,IHttpClientFactory factory,CancellationToken ct)=>{
    try
    {
        using var response=await factory.CreateClient("inventory").GetAsync($"/stock/{id}",ct);
        if(response.StatusCode==System.Net.HttpStatusCode.NotFound) return Results.NotFound();
        if(!response.IsSuccessStatusCode) return Results.StatusCode(503);
        return Results.Ok(await response.Content.ReadFromJsonAsync<Stock>(cancellationToken:ct));
    }
    catch(HttpRequestException) { return Results.StatusCode(503); }
    catch(OperationCanceledException) when(!ct.IsCancellationRequested) { return Results.StatusCode(503); }
});
app.Run();
record Stock(int Id,int Available);
