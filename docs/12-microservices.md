# 12 — Microservices: monolitten dağıtık sisteme

[🏠 Müfredat](../README.md) · [← Önceki ders](11-auth-jwt.md)

## Monolit ve mikroservis
Monolit tek dağıtım birimidir; modüler monolit içeride sınırları korur. Mikroservisler bağımsız dağıtılabilen, iş yeteneği etrafında bölünmüş servislerdir. Ayrı servis demek otomatik olarak iyi mimari demek değildir; ağ, operasyon ve tutarlılık maliyetleri doğurur.

```mermaid
flowchart LR
 C[İstemci] --> G[Gateway]
 G --> O[Sipariş API]
 G --> B[Katalog API]
 O --> OD[(Sipariş DB)]
 B --> BD[(Katalog DB)]
 O --> Q[Broker]
 Q --> N[Bildirim]
```

## İki API ile uygulama
```bash
dotnet new web -n InventoryApi
dotnet new web -n OrdersApi
```
InventoryApi Program.cs:
```csharp
var app = WebApplication.Create(args);
app.MapGet("/stock/{id:int}", (int id) => new { Id = id, Available = 10 });
app.Run();
```
OrdersApi Program.cs:
```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient("inventory", c =>
{
    c.BaseAddress = new Uri("http://localhost:5051");
    c.Timeout = TimeSpan.FromSeconds(3);
});
var app = builder.Build();
app.MapGet("/availability/{id:int}", async (int id, IHttpClientFactory factory, CancellationToken ct) =>
{
    try
    {
        var result = await factory.CreateClient("inventory")
            .GetFromJsonAsync<Stock>($"/stock/{id}", ct);
        return Results.Ok(result);
    }
    catch (HttpRequestException)
    {
        return Results.StatusCode(503);
    }
    catch (OperationCanceledException) when (!ct.IsCancellationRequested)
    {
        return Results.StatusCode(503);
    }
});
app.Run();
record Stock(int Id, int Available);
```
Ayrı terminallerde `dotnet run --project InventoryApi --urls http://localhost:5051` ve `dotnet run --project OrdersApi --urls http://localhost:5052` çalıştır. /availability/1 çağır, sonra InventoryApi'yi kapat ve tekrar dene. Örnek stok sorgusudur, gerçek rezervasyon yapmaz.

## Dağıtık sistem problemleri
Timeout ağ çağrısını sınırlar. Retry yalnız geçici ve güvenle tekrarlanabilir hatalarda, backoff ve jitter ile yapılır. Circuit breaker sürekli bozulan bağımlılığı bir süre çağırmayı durdurur. Idempotency aynı işlemin iki kez iş etkisi yaratmamasıdır.
Saga birden fazla yerel transaction'ı telafi adımlarıyla koordine eder. Outbox iş kaydı ve olay kaydını aynı DB transaction'ında saklar; ayrı worker olayı yayınlar. Consumer tekrar gelen olayı güvenle işlemelidir. Eventual consistency sistemin bir süre sonra tutarlı hale gelmesini hedefler.

## Alıştırma
Ödeme başarısız olursa stok rezervasyonunu geri alan bir Saga çiz. Sipariş ve katalog servislerinin sahip olduğu alanları listele. Hangi şartlarda modüler monolit daha uygun olur?
Kaynak: [Cloud-native .NET](https://learn.microsoft.com/dotnet/architecture/cloud-native/).

---
[Sonraki ders →](13-message-brokers.md) · [İlerleme takibi](../PROGRESS.md)
