# 07 — LINQ: koleksiyonları sorgulamak

[🏠 Müfredat](../README.md) · [← Önceki ders](06-solid.md)

> Kodları okuyup geçme. Yeni bir .NET 10 console projesi aç, her bağımsız örneği ayrı ayrı Program.cs içine yazarak dene. Bir örnek önceki değişkenleri kullanıyorsa aynı dosyada devam et.

## 1. LINQ nedir?

Language Integrated Query, veri koleksiyonlarını C# içinde filtrelemek, dönüştürmek, sıralamak ve gruplamak için ortak bir yaklaşım sunar.

```csharp
var kitaplar = new List<Kitap>
{
    new("C#", "Yazılım", 150m),
    new("SQL", "Yazılım", 90m),
    new("Roman", "Edebiyat", 120m)
};
var sonuc = kitaplar
    .Where(k => k.Fiyat >= 100m)
    .OrderBy(k => k.Fiyat)
    .Select(k => k.Ad)
    .ToList();
Console.WriteLine(string.Join(", ", sonuc)); // Roman, C#

record Kitap(string Ad, string Kategori, decimal Fiyat);
```

`k => k.Fiyat >= 100m` bir lambda ifadesidir: her kitap için doğru/yanlış üretir. Where filtreler; Select şekillendirir.

```mermaid
flowchart LR
 A[3 kitap] --> B[Where: 2 kitap]
 B --> C[OrderBy: sıralı]
 C --> D[Select: 2 isim]
 D --> E[ToList]
```

| Metot | Amaç |
|---|---|
| Any | En az bir eşleşme |
| All | Hepsi koşula uygun mu |
| FirstOrDefault | İlk eşleşme veya varsayılan değer |
| SingleOrDefault | En çok bir eşleşme beklentisi |
| Sum / Average | Toplam / ortalama |
| GroupBy | Gruplama |
| Skip / Take | Sayfalama |

## 2. Gruplama

```csharp
var rapor = kitaplar.GroupBy(k => k.Kategori)
    .Select(g => new { Kategori = g.Key, Adet = g.Count(), Toplam = g.Sum(x => x.Fiyat) });
foreach (var satir in rapor)
    Console.WriteLine($"{satir.Kategori}: {satir.Toplam}");
```

## 3. Deferred execution

Birçok LINQ operatörü sorguyu tanımlar, enumerate edilince çalıştırır. ToList anlık sonuç oluşturur. Kaynak değişirse yeniden enumerate edilen sorgunun sonucu değişebilir.

IEnumerable uygulama içi dolaşımı temsil eder. IQueryable EF Core gibi sağlayıcılarda expression tree üzerinden SQL'e çevrilebilir. Erken ToList çağırmak gereksiz veri çekebilir. EF her .NET metodunu SQL'e çeviremez.

## 4. Alıştırmalar
- 100 TL'den ucuz kitapları listele.
- Kategori başına en pahalı kitabı bul.
- Kitapları OrderBy(k => k.Ad).ThenBy(k => k.Fiyat) ile sıralayıp ilk iki kaydı al.
- Boş koleksiyonda First ve FirstOrDefault farkını test et.

Kaynak: [LINQ](https://learn.microsoft.com/dotnet/csharp/linq/).


---

## Derinlemesine 1 — Sorgu mantığını döngüyle karşılaştır

LINQ sihirli bir kısaltma değil; koleksiyon üzerinde çalıştırılacak işlemleri ifade etmenin bir yoludur. Önce aynı problemi döngüyle çözebilmelisin. Elimizdeki kitapların 100 TL üzerindekilerinin isimlerini alalım.

```csharp
var books = new List<Book> {
    new(1,"C#",150m,"Yazılım"), new(2,"SQL",90m,"Yazılım"),
    new(3,"Roman",120m,"Edebiyat"), new(4,"Docker",200m,"Yazılım")
};
var names = new List<string>();
foreach (var book in books)
    if (book.Price > 100m) names.Add(book.Title);
var linqNames = books.Where(b => b.Price > 100m).Select(b => b.Title).ToList();
Console.WriteLine(string.Join(", ", names));
Console.WriteLine(string.Join(", ", linqNames));
record Book(int Id, string Title, decimal Price, string Category);
```

İki yöntem de C#, Roman, Docker üretir. Where bir predicate (bool döndüren koşul), Select bir selector (dönüşüm) bekler. Lambda'nın sol tarafı giriş, sağ tarafı sonuçtur. Sorgu sırasını takip et: önce filtre, sonra dönüşüm. Önce Title'a Select yaparsan artık Price'a erişemezsin.

### Metotların davranışını tek tek öğren

| Operatör | Örnek | Kritik ayrıntı |
|---|---|---|
| Where | books.Where(b => b.Price > 100) | Koşula uyan öğeler |
| Select | books.Select(b => b.Title) | Her öğeyi dönüştürür |
| SelectMany | orders.SelectMany(o => o.Lines) | İç içe koleksiyonu düzleştirir |
| OrderBy | books.OrderBy(b => b.Price) | Artan sıralama |
| ThenBy | .ThenBy(b => b.Id) | Önceki sıralamaya ikinci ölçüt |
| Any | books.Any(b => b.Id == 1) | İlk eşleşmede durabilir |
| All | books.All(b => b.Price > 0) | Boş koleksiyonda true |
| First | books.First() | Boşsa exception |
| FirstOrDefault | books.FirstOrDefault(...) | Yoksa default, class için null |
| Single | books.Single(b => b.Id == 1) | Tam bir eşleşme zorunlu |
| Count | books.Count(b => b.Price > 100) | Eşleşme sayısı |
| Distinct | books.Select(b => b.Category).Distinct() | Tekilleştirme |
| GroupBy | books.GroupBy(b => b.Category) | Anahtara göre gruplar |
| ToDictionary | books.ToDictionary(b => b.Id) | Tekrarlı anahtar hata |
| Skip / Take | books.Skip(10).Take(10) | Sayfalama |

İlk örnekteki books değişkenini kullan. Category'ye göre grupla, her grup için ortalama fiyat ve ürün sayısını hesapla:

```csharp
var report = books.GroupBy(b => b.Category)
    .Select(g => new {
        Category = g.Key,
        Count = g.Count(),
        Average = g.Average(b => b.Price)
    })
    .OrderByDescending(r => r.Count).ToList();
foreach (var row in report)
    Console.WriteLine($"{row.Category}: {row.Count}, {row.Average:F2}");
```

Beklenen: Yazılım 3 kitap, ortalama yaklaşık 146.67; Edebiyat 1 kitap, 120.00. GroupBy boş grup oluşturmaz. Average boş bir non-nullable sayı dizisinde hata verebilir; toplam için Sum boş dizide sıfır döndürür.

## Derinlemesine 2 — Deferred execution ve enumeration

```csharp
var numbers = new List<int> { 1, 2, 3 };
var query = numbers.Where(n => n > 2);
var snapshot = query.ToList();
numbers.Add(4);
Console.WriteLine(string.Join(",", query));    // 3,4
Console.WriteLine(string.Join(",", snapshot)); // 3
```

Sorgu oluşturulduğunda filtre her zaman hemen çalışmaz; enumerate edilince çalışır. ToList o andaki sonucu materyalize eder. Bir sorguyu iki defa enumerate etmek iki defa iş yüküne veya veri tabanı çağrısına neden olabilir. OrderBy ve GroupBy gibi işlemler gerektiğinde kaynağı tamponlar; her LINQ işlemi aynı bellek davranışına sahip değildir.

```mermaid
flowchart LR
 A["IEnumerable kaynağı"] --> B["Where (sorgu tanımı)"]
 B --> C["Select (sorgu tanımı)"]
 C --> D{"Enumerate edildi mi?"}
 D -- Hayır --> E["Henüz sonuç yok"]
 D -- Evet --> F["İşlemleri uygula"]
 F --> G["ToList: anlık liste"]
```

IEnumerable<T> .NET üzerinde öğeleri enumerate eder. IQueryable<T> ifade ağacı oluşturup sağlayıcının sorguya çevirmesine imkân verir. EF Core örneğinde Where ve Select genellikle SQL'e çevrilir. `db.Books.ToList().Where(...)` tüm kayıtları belleğe getirir; `db.Books.Where(...).ToListAsync(ct)` filtreyi mümkünse DB'ye taşır. ToQueryString ile üretilen SQL'i incele. Her .NET metodu çevrilemez; çeviri ve sağlayıcı sınırlarını test et.

## Derinlemesine 3 — Join, SelectMany ve sayfalama

```csharp
var orders = new[] { new Order(10, 1), new Order(11, 3) };
var customers = new[] { new Customer(1, "Ayşe"), new Customer(2, "Can") };
var joined = orders.Join(customers, o => o.CustomerId, c => c.Id,
    (o,c) => new { OrderId = o.Id, CustomerName = c.Name });
foreach(var row in joined) Console.WriteLine(row);
// Yalnız Order 10 eşleşir
record Order(int Id, int CustomerId);
record Customer(int Id, string Name);
```

Join iç birleştirme mantığıdır; eşleşmeyen sipariş yok olur. Sol birleştirmede eşleşmeyen sol kayıtlar da kalır; GroupJoin ve DefaultIfEmpty ile ifade edilebilir. Veritabanı ilişkilerinde navigation property üzerinden projection çoğu zaman daha okunaklıdır.

Offset sayfalama: page 1, size 20 -> Skip(0).Take(20). page 2 -> Skip(20).Take(20). Mutlaka deterministik OrderBy ve benzersiz ikinci anahtar belirle. Büyük offset'ler pahalı olabilir; keyset pagination son görülen ID/tarih üzerinden devam eder. Veri değişirken offset ile tekrar veya atlama olabilir.

### Çözümlü egzersizler

1. En pahalı üç kitabı getir: `books.OrderByDescending(b => b.Price).ThenBy(b => b.Id).Take(3)`.
2. Kategorileri tekilleştir: `books.Select(b => b.Category).Distinct()`.
3. Bir kitabın var olup olmadığını kontrol et: `books.Any(b => b.Id == 42)`. Tüm eşleşmeleri saymak gereksiz olabilir.
4. 100–200 arası fiyatları listele: `books.Where(b => b.Price >= 100 && b.Price <= 200)`.
5. Yazılım kategorisinde toplam fiyat: `books.Where(b => b.Category == "Yazılım").Sum(b => b.Price)` -> 440.

### Hata avı ve mülakat

- FirstOrDefault sonucu null olabilir; property'ye erişmeden kontrol et.
- OrderBy'dan sonra yeni OrderBy önceki sıralama ölçütünü ikinci kriter olarak korumaz; ThenBy kullan.
- Query'yi defalarca enumerate ediyorsan ölç ve gerekiyorsa materyalize et.
- LINQ her zaman döngüden hızlı mı? Hayır; okunabilirlik ve ölçülen maliyeti değerlendir.
- IQueryable ve IEnumerable farkı? Sağlayıcıya çevrilebilen sorgu ifadesi ile .NET enumeration ayrımı.

**Geçiş kriteri:** 20 kitaplık veri setinde filtre, sıralama, projection, grup raporu, join ve sayfalama yaz. Her sorgunun beklenen sonucunu önce elle hesapla.

---
[Sonraki ders →](08-async-await.md) · [İlerleme takibi](../PROGRESS.md)
