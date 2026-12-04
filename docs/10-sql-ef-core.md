# 10 — SQL ve Entity Framework Core

[🏠 Müfredat](../README.md) · [← Önceki ders](09-http-web-api.md)

## Veritabanı temelleri
Tablo satır ve sütunlardan oluşur. Primary key satırı benzersiz tanımlar; foreign key başka tabloya bağlar. SQL sorgu dilidir. CRUD create, read, update, delete demektir.

```sql
CREATE TABLE Books (Id INTEGER PRIMARY KEY, Title TEXT NOT NULL, Price DECIMAL(10,2) NOT NULL);
INSERT INTO Books VALUES (1, 'C#', 150);
SELECT Title, Price FROM Books WHERE Price >= 100 ORDER BY Price;
UPDATE Books SET Price = 180 WHERE Id = 1;
DELETE FROM Books WHERE Id = 1;
```

```mermaid
erDiagram
 CATEGORY ||--o{ BOOK : contains
 BOOK ||--o{ ORDER_ITEM : appears_in
 ORDERS ||--|{ ORDER_ITEM : contains
```

## EF Core nedir?
ORM, nesnelerle ilişkisel veritabanı arasındaki eşlemeyi yönetir. DbContext değişiklikleri takip eder, DbSet sorgulama giriş noktasıdır. Migration şema değişikliklerini sürümlendirir.

```bash
dotnet new web -n EfBooks -f net10.0
cd EfBooks
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 10.0.0
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.0
dotnet tool install --global dotnet-ef --version 10.0.0
```
Program.cs (eğitim amaçlı sabit SQLite bağlantısı):
```csharp
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<BookDb>(o => o.UseSqlite("Data Source=books.db"));
var app = builder.Build();
app.MapGet("/books", async (BookDb db, CancellationToken ct) =>
    await db.Books.AsNoTracking().OrderBy(b => b.Id).ToListAsync(ct));
app.MapPost("/books", async (Book input, BookDb db, CancellationToken ct) =>
{
    if (input.Id != 0 || string.IsNullOrWhiteSpace(input.Title) || input.Price <= 0)
        return Results.BadRequest();
    db.Books.Add(input);
    await db.SaveChangesAsync(ct);
    return Results.Created($"/books/{input.Id}", input);
});
app.Run();
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public decimal Price { get; set; }
}
public class BookDb(DbContextOptions<BookDb> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
}
```
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```
Öğrenme örneğinde entity doğrudan alınmıştır; gerçek API'de ayrı DTO kullan. Sabit paket sürümleri örnek içindir; aynı major sürümün desteklenen güncel yamalarını kullan.

## Performans ve güvenlik
AsNoTracking salt okunur sorguda tracking maliyetini azaltır. Select ile yalnız gerekli kolonları al. Index filtre ve sıralamayı hızlandırabilir fakat yazma maliyeti getirir. N+1 problemi döngü içinde tekrar sorgu çalıştırmaktır. Kullanıcı girdisini SQL metnine birleştirme, parametreli sorgu kullan. SaveChanges çoğu ilişkisel sağlayıcıda tek çağrıyı transaction içinde yapar. Eşzamanlı stok düşümü için concurrency kontrolü gerekir.

## Alıştırma
Kategori entity'si ekle, foreign key oluştur, ikinci migration üret. GET /books/{id} ve DELETE endpoint ekle. SQL loglarını incele. SQLite decimal sıralama gibi sağlayıcıya özgü sınırlamalara dikkat et.
Kaynak: [EF Core](https://learn.microsoft.com/ef/core/).

---
[Sonraki ders →](11-auth-jwt.md) · [İlerleme takibi](../PROGRESS.md)
