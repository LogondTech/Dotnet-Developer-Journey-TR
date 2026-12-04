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

## Derinlemesine 1 — İstek ağda nasıl ilerler?

Kullanıcı bir URL açtığında DNS alan adını IP adresine çözer. HTTPS bağlantısında TLS sunucuyu doğrulamaya ve trafiği şifrelemeye yardım eder. HTTP istek metodu, hedef, headers ve gerekiyorsa body taşır. HTTP/1.1 ve HTTP/2 genellikle TCP üzerinde, HTTP/3 QUIC üzerinde çalışır. Uygulama seviyesinde HTTP stateless kabul edilir; oturum ve kimlik bilgileri ayrıca taşınır.

```http
POST /api/books HTTP/1.1
Host: localhost:5050
Content-Type: application/json
Accept: application/json

{"title":"C#","price":150}
```

Content-Type gönderilen içeriğin türünü, Accept tercih edilen yanıt türünü anlatır. GET kaynak okuma için safe, PUT ve DELETE semantik olarak idempotent, POST genellikle idempotent değildir. Idempotent aynı isteğin amaçlanan iş etkisinin tekrarda büyümemesi demektir; her yanıtın aynı olması gerekmez.

## Derinlemesine 2 — ASP.NET Core pipeline

```mermaid
flowchart TD
 A[HTTP isteği / Kestrel] --> B[Exception Handler]
 B --> C[Routing]
 C --> D[Authentication]
 D --> E[Authorization]
 E --> F[Endpoint / Controller]
 F --> G[Application service]
 G --> H[Repository / DB]
 H --> I[HTTP response]
```

Kestrel web sunucusudur. Middleware istek üzerinde işlem yapıp next'i çağırabilir veya kısa devre ile yanıt verebilir. Middleware kayıt sırası önemlidir; exception handler sonraki bileşenlerdeki hataları yakalayabilmek için erken olmalıdır. Authentication kimliği oluşturur, authorization yetki kontrol eder. Reverse proxy arkasında forwarded header ayarlarını yalnız güvenilen proxy'ler için yapılandır.

### Controller tabanlı CRUD laboratuvarı

```bash
dotnet new webapi -n ControllerBooks --use-controllers -f net10.0
cd ControllerBooks
```

Program.cs:
```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<BookStore>();
var app = builder.Build();
app.UseExceptionHandler();
app.MapControllers();
app.Run();
```

BookStore.cs:
```csharp
using System.Collections.Concurrent;
public record Book(int Id, string Title, decimal Price);
public class BookStore
{
    private int nextId;
    private readonly ConcurrentDictionary<int, Book> books = new();
    public Book[] All() => books.Values.OrderBy(b => b.Id).ToArray();
    public Book? Find(int id) => books.GetValueOrDefault(id);
    public Book Add(string title, decimal price)
    {
        int id = Interlocked.Increment(ref nextId);
        var book = new Book(id, title, price);
        books[id] = book;
        return book;
    }
    public bool Delete(int id) => books.TryRemove(id, out _);
    public bool Update(int id, string title, decimal price)
    {
        if (!books.TryGetValue(id, out var current)) return false;
        return books.TryUpdate(id, new Book(id,title,price), current);
    }
}
```

Controllers/BooksController.cs:
```csharp
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

public record BookRequest(
    [Required, StringLength(200)] string Title,
    [Range(typeof(decimal), "0.01", "1000000")] decimal Price);

[ApiController]
[Route("api/books")]
public class BooksController(BookStore store) : ControllerBase
{
    [HttpGet]
    public ActionResult<Book[]> All() => Ok(store.All());

    [HttpGet("{id:int}")]
    public ActionResult<Book> Get(int id)
    {
        var book = store.Find(id);
        return book is null ? NotFound() : Ok(book);
    }
    [HttpPost]
    public ActionResult<Book> Post(BookRequest request)
    {
        var book = store.Add(request.Title.Trim(), request.Price);
        return CreatedAtAction(nameof(Get), new { id = book.Id }, book);
    }
    [HttpPut("{id:int}")]
    public IActionResult Put(int id, BookRequest request)
    {
        if (store.Find(id) is null) return NotFound();
        return store.Update(id, request.Title.Trim(), request.Price)
            ? NoContent() : Conflict();
    }
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) =>
        store.Delete(id) ? NoContent() : NotFound();
}
```

[ApiController] model doğrulaması başarısız olduğunda otomatik 400 üretir. Route controller temel yolunu, HttpGet/HttpPost metot eşlemesini belirler. CreatedAtAction 201 ve Location header üretir. DTO dış sözleşmedir, domain entity'nin bütün property'lerini dışarıya açma. Singleton store thread-safe koleksiyon kullanır; gerçek kalıcı DB ve concurrency politikası yerine geçmez.

```bash
dotnet run --urls http://localhost:5050
# başka terminal
curl -i http://localhost:5050/api/books
curl -i -X POST http://localhost:5050/api/books -H "Content-Type: application/json" -d '{"title":"C#","price":150}'
curl -i http://localhost:5050/api/books/1
curl -i -X PUT http://localhost:5050/api/books/1 -H "Content-Type: application/json" -d '{"title":"C# 2","price":180}'
curl -i -X DELETE http://localhost:5050/api/books/1
```

Windows PowerShell'de curl takma adı sorun çıkarırsa curl.exe veya Invoke-RestMethod kullan. Postman/Bruno gibi istemcilerle aynı istekleri deneyebilirsin.

## Derinlemesine 3 — API sözleşmesi, validation ve production konuları

- OpenAPI endpoint, model, parametre ve yanıtları makine okunabilir tarif eder. .NET webapi şablonundaki AddOpenApi/MapOpenApi geliştirme ortamında sözleşme üretmek için kullanılabilir.
- Pagination: varsayılan 20, maksimum 100 kayıt gibi sınır koy. Sıralamayı kararlı yap.
- ProblemDetails: title, status, type, detail gibi standart hata alanları kullan; teknik sırları açma.
- CORS: tarayıcının farklı origin'e erişim politikasını yapılandırır. Kimlik doğrulama değildir; gereksiz tüm origin izninden kaçın.
- Rate limiting: aşırı isteği 429 ile sınırla; proxy ve birden fazla replica senaryosunda dağıtık politikayı düşün.
- HTTPS, güvenli header'lar, boyut sınırı, doğrulama, kullanıcı yetkisi ve log redaction önemlidir.
- API versioning: geriye uyumsuz sözleşme değişikliği istemciyi bozabilir. Önce geriye uyumluluk, sonra açık sürümleme stratejisi.

### Çözümlü senaryolar

| Senaryo | Beklenen |
|---|---|
| Geçerli POST | 201 + Location |
| Fiyat -10 | 400 |
| Olmayan id | 404 |
| Token gerekli, token yok | 401 |
| Kimlik var, yetki yok | 403 |
| Eşzamanlı çakışma | 409 (politika gereği) |
| Sınır aşımı | 429 |
| Beklenmeyen hata | 500 |

### Sınav
Controller ve minimal API farkı yapısal tercih ve framework özellikleridir; birinin her zaman daha iyi olduğu söylenemez. Middleware tüm isteklerde mi çalışır? Pipeline'a bağlıdır, kısa devre olabilir. GET isteği stok azaltmalı mı? Hayır, safe semantiği bozar. DTO neyi çözer? Dış sözleşmeyi ve izin verilen girdileri ayırır.

**Geçiş kriteri:** API'yi sıfırdan oluştur, CRUD isteklerinin başarılı ve başarısız yanıtlarını kaydet, servis katmanına iş kuralı taşı ve otomatik HTTP testi ekle.

---
[Sonraki ders →](10-sql-ef-core.md) · [İlerleme takibi](../PROGRESS.md)
