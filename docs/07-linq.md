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
[Sonraki ders →](08-async-await.md) · [İlerleme takibi](../PROGRESS.md)
