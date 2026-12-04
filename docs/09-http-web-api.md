# 09 — HTTP, REST ve ASP.NET Core Web API

[🏠 Müfredat](../README.md) · [← Önceki ders](08-async-await.md)

## HTTP nedir?
Tarayıcı veya mobil uygulama bir sunucuya HTTP isteği gönderir. API, uygulamanın sunduğu programlanabilir arayüzdür. REST kaynakları URL ve HTTP semantiği ile modelleyen bir mimari yaklaşımdır. JSON veri alışverişinde sık kullanılır.

| Metot | İşlev | Örnek |
|---|---|---|
| GET | Oku | /books/1 |
| POST | Oluştur | /books |
| PUT | Kaynağı değiştir | /books/1 |
| PATCH | Kısmi değişiklik | /books/1 |
| DELETE | Sil | /books/1 |

200 başarılı, 201 oluşturuldu, 204 içeriksiz başarı, 400 geçersiz istek, 401 kimlik doğrulanmadı, 403 yetki yok, 404 bulunamadı, 409 çakışma, 500 beklenmeyen hata.

```mermaid
sequenceDiagram
 participant C as İstemci
 participant M as Middleware
 participant A as API endpoint
 participant S as Servis
 C->>M: GET /books/1
 M->>A: İstek
 A->>S: Kitabı bul
 S-->>A: Kitap
 A-->>C: 200 + JSON
```

## İlk API
```bash
dotnet new web -n BooksApi -f net10.0
cd BooksApi
```
Program.cs:
```csharp
using System.Collections.Concurrent;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var books = new ConcurrentDictionary<int, Book>();
books[1] = new Book(1, "C#", 150m);
int lastId = 1;

app.MapGet("/books", () => books.Values.ToArray());
app.MapGet("/books/{id:int}", (int id) =>
    books.TryGetValue(id, out var b) ? Results.Ok(b) : Results.NotFound());
app.MapPost("/books", (CreateBook input) =>
{
    if (string.IsNullOrWhiteSpace(input.Title) || input.Price <= 0)
        return Results.BadRequest("Başlık ve pozitif fiyat gerekli.");
    int id = Interlocked.Increment(ref lastId);
    var book = new Book(id, input.Title, input.Price);
    books[id] = book;
    return Results.Created($"/books/{id}", book);
});
app.MapDelete("/books/{id:int}", (int id) =>
    books.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound());
app.Run();
record Book(int Id, string Title, decimal Price);
record CreateBook(string Title, decimal Price);
```
```bash
dotnet run --urls http://localhost:5050
curl http://localhost:5050/books/1
curl -X POST http://localhost:5050/books -H "Content-Type: application/json" -d '{"title":"SQL","price":100}'
```
Bu örnekte veri bellektedir; yeniden başlatınca kaybolur. DTO (CreateBook) dışarıdan kabul edilen alanları sınırlar. Routing URL'yi endpoint'e bağlar. Model binding JSON'u C# nesnesine dönüştürür.

## Controller ve middleware
Büyük API'lerde controller sınıfları ve servis katmanı kullanılabilir. AddControllers ve MapControllers gerekir. Middleware HTTP işlem hattında sırayla çalışır; exception handler, authentication ve authorization doğru sırada olmalıdır. HTTPS üretim ortamında zorunlu tutulmalıdır.

## Alıştırma
PUT endpoint ekle; bulunmayan id için 404 dön. Geçersiz fiyat için 400 doğrula. Sayfalama için page ve pageSize parametreleri ekle; üst sınır belirle.
Kaynak: [ASP.NET Core](https://learn.microsoft.com/aspnet/core/).

---
[Sonraki ders →](10-sql-ef-core.md) · [İlerleme takibi](../PROGRESS.md)
