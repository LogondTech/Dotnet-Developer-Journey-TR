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

## Derinlemesine 1 — İlişkisel veri modelini tasarlamak

Sipariş tablosunda tüm kitap adlarını virgülle tek hücrede tutarsan tek tek sorgulama, fiyat ve adet yönetimi zorlaşır. Order ve OrderLine ayır. Primary key benzersiz kimlik, foreign key ilişki bütünlüğü, unique constraint benzersizlik kuralı, NOT NULL zorunluluk, CHECK veri kuralı sağlar. Normalizasyon tekrarlı ve çelişkili veriyi azaltır. Sipariş anındaki fiyatı OrderLine'da saklamak bilinçli tarihsel snapshot'tır.

```sql
CREATE TABLE Categories (
    Id INTEGER PRIMARY KEY,
    Name TEXT NOT NULL UNIQUE
);
CREATE TABLE Books (
    Id INTEGER PRIMARY KEY,
    CategoryId INTEGER NOT NULL REFERENCES Categories(Id),
    Title TEXT NOT NULL,
    PriceCents INTEGER NOT NULL CHECK (PriceCents > 0),
    Stock INTEGER NOT NULL CHECK (Stock >= 0)
);
INSERT INTO Categories VALUES (1, 'Yazılım'), (2, 'Edebiyat');
INSERT INTO Books VALUES
    (1,1,'C#',15000,10),(2,1,'SQL',9000,5),(3,2,'Roman',12000,0);
SELECT b.Title, c.Name, b.PriceCents
FROM Books b JOIN Categories c ON c.Id = b.CategoryId
WHERE b.Stock > 0 ORDER BY b.PriceCents;
SELECT c.Name, COUNT(b.Id) AS BookCount, SUM(b.Stock) AS TotalStock
FROM Categories c LEFT JOIN Books b ON b.CategoryId=c.Id
GROUP BY c.Id,c.Name;
```

İlk sorgu SQL ve C# döndürür. İkinci sorgu kategori başına stok raporu verir. SQLite'da kuruş gibi integer alt birim kullanmak parasal değer karşılaştırmalarını kolaylaştırır; para birimi ve rounding yine belirlenmelidir. SQL Server/PostgreSQL decimal/numeric destekleri farklıdır.

```mermaid
erDiagram
 CATEGORY ||--o{ BOOK : categorizes
 CUSTOMER ||--o{ ORDERS : places
 ORDERS ||--|{ ORDER_LINE : contains
 BOOK ||--o{ ORDER_LINE : references
```

### Index ve transaction

```sql
CREATE INDEX IX_Books_CategoryId_Stock ON Books(CategoryId, Stock);
BEGIN TRANSACTION;
UPDATE Books SET Stock = Stock - 2 WHERE Id = 1 AND Stock >= 2;
-- Uygulama etkilenen satır sayısını kontrol etmeli.
-- Sipariş ve satırları aynı transaction içinde kaydet.
COMMIT;
```

Index veri tabanının bazı kayıtları daha az tarayarak bulmasını sağlayabilir; her sorguyu hızlandırmaz. Query plan ile kontrol et. Transaction ACID özelliklerini hedefler: Atomicity (hepsi veya hiçbiri), Consistency (geçerli durum), Isolation (eşzamanlı işlemlerin etkisi), Durability (commit sonrası kalıcılık). İzolasyon seviyeleri ve sağlayıcı davranışları farklıdır. Ayrı SELECT stok ve UPDATE yapıp arada başka işlemi hesaba katmamak overselling oluşturabilir.

## Derinlemesine 2 — EF Core entity ve ilişkiler

```csharp
using Microsoft.EntityFrameworkCore;
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<CatalogBook> Books { get; set; } = [];
}
public class CatalogBook
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int PriceCents { get; set; }
    public int Stock { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}
public class CatalogDb(DbContextOptions<CatalogDb> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<CatalogBook> Books => Set<CatalogBook>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Category>().HasIndex(x => x.Name).IsUnique();
        model.Entity<CatalogBook>().Property(x => x.Title).HasMaxLength(200);
        model.Entity<CatalogBook>().HasOne(x => x.Category)
            .WithMany(x => x.Books).HasForeignKey(x => x.CategoryId);
        model.Entity<CatalogBook>().HasIndex(x => new { x.CategoryId, x.Stock });
    }
}
```

DbContext unit-of-work benzeri değişiklik takibi yapar. Add entity durumunu Added, değişen tracked entity Modified olarak izler; SaveChanges SQL üretir. AsNoTracking okumada tracking'i kapatır. DbContext kısa ömürlü, genellikle request scoped olmalı. Bir DbContext üzerinde paralel sorgu başlatma.

```csharp
// Endpoint veya scoped servis içinde
var result = await db.Books.AsNoTracking()
    .Where(b => b.Stock > 0)
    .OrderBy(b => b.Id)
    .Select(b => new { b.Id, b.Title, b.PriceCents, Category = b.Category.Name })
    .Take(20).ToListAsync(ct);
```

Projection yalnız gereken kolonları getirir. Include ilişkili entity'leri yüklemek için kullanılır; birden fazla koleksiyon Include cartesian explosion oluşturabilir. AsSplitQuery bazı durumlarda yardımcı olur, birden fazla sorgu ve tutarlılık etkisini değerlendir. Lazy loading kullanırken N+1'e dikkat: her kitap için ayrı kategori sorgusu oluşabilir.

### Migration ve ortam stratejisi

```bash
dotnet ef migrations add AddCategories
dotnet ef migrations list
dotnet ef database update
dotnet ef migrations script --idempotent -o migration.sql
```

İdempotent SQL script her sağlayıcıda desteklenmez (SQLite sınırlamaları vardır). Üretimde script veya migration bundle'ı gözden geçir, yedek al, kontrollü dağıtım yap. Aynı anda tüm API replica'larının kontrolsüz migration çalıştırması risklidir. EnsureCreated migration geçmişi yönetmez; geçici demo/test ile production'ı karıştırma.

## Derinlemesine 3 — Optimistic concurrency ve atomik stok

EF Core concurrency token güncelleme sırasında okunan eski değeri WHERE koşulunda kontrol edebilir; başka işlem değiştirdiyse DbUpdateConcurrencyException oluşur. SQL Server rowversion, SQLite uygulama yönetimli token gibi seçenekler sunar. Stok için basit atomik güncelleme:

```csharp
if (quantity <= 0) return Results.BadRequest();
int changed = await db.Books
    .Where(b => b.Id == bookId && b.Stock >= quantity)
    .ExecuteUpdateAsync(s => s.SetProperty(b => b.Stock, b => b.Stock - quantity), ct);
if (changed == 0) return Results.Conflict("Stok yok veya ürün bulunamadı.");
return Results.NoContent();
```

Bu örnek endpoint gövdesidir; sipariş kaydı da varsa her ikisini aynı transaction içinde yap. ExecuteUpdate change tracker'ı atlar; tracked nesnelerde eski veri kalabilir. Retry sonrası siparişin iki kez yaratılmasını önlemek için benzersiz idempotency key kullan.

### Güvenlik, performans ve sınav

- Parametreli LINQ ve FromSql interpolasyonunu tercih et; birleştirilmiş raw SQL metni injection riski.
- Geliştirmede SQL loglarını aç, üretimde hassas değerleri loglama.
- DB bağlantı parolasını user-secrets/secret store üzerinden yönet.
- N+1'i log sayısı ve sorgu izleriyle teşhis et.
- Foreign key ve unique constraint yalnız uygulama kontrolünden daha güçlüdür; yarış durumunda DB de kuralı uygular.
- DB backup almak yeterli mi? Hayır, geri yüklemeyi de test et.

**Çözümlü görev:** Category ve Book ilişkisini migration ile kur. Bir kategoriye 3 kitap ekle. Sadece stokta olanları kategori adıyla 10'arlı sayfala. SQL'i ToQueryString ile incele. İki eşzamanlı satın alma simülasyonunda stok negatife düşmemeli. Testte geçici ayrı DB kullan.

**Geçiş kriteri:** CRUD dışında JOIN, GROUP BY, index, transaction, migration, tracking ve concurrency kavramlarını çalıştırıp açıklayabil.

---
[Sonraki ders →](11-auth-jwt.md) · [İlerleme takibi](../PROGRESS.md)
