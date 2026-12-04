# 01 — C# temelleri: değişken, koşul, döngü, metot

[🏠 Müfredat](../README.md) · [← Önceki ders](00-baslangic.md)

> Kodları okuyup geçme. Yeni bir .NET 10 console projesi aç, her bağımsız örneği ayrı ayrı Program.cs içine yazarak dene. Bir örnek önceki değişkenleri kullanıyorsa aynı dosyada devam et.

## 1. Değişkenler ve veri tipleri

Değişkeni üzerinde isim yazan bir kutu gibi düşün. İçinde tutabileceği değer türü belirlenir.

| Tür | Örnek | Kullanım |
|---|---|---|
| int | 5 | Tam sayı |
| decimal | 19.99m | Para hesapları |
| double | 3.14 | Yaklaşık kesirli sayılar |
| string | "Kitap" | Metin |
| bool | true | Doğru/yanlış |
| DateTime | DateTime.UtcNow | Tarih ve saat |

```csharp
string urun = "C# Kitabı";
decimal fiyat = 120m;
int adet = 3;
bool stokta = true;
decimal toplam = fiyat * adet;
Console.WriteLine($"{urun}: {toplam} TL");
```

`m` eki sabitin decimal olduğunu söyler. `var` derleyicinin türü çıkarmasını sağlar; değişken dinamik türde olmaz.

## 2. Koşullar ve operatörler

`==` eşitlik karşılaştırır, `=` atama yapar. `&&` iki koşulun da, `||` en az birinin doğru olmasını ister.

```csharp
if (stokta && adet > 0)
{
    if (toplam >= 250m)
        toplam *= 0.90m;
    Console.WriteLine($"Ödenecek: {toplam:F2}");
}
else
{
    Console.WriteLine("Sipariş verilemez.");
}
```

Yukarıdaki değerlerle toplam 360, indirimli sonuç 324 TL olur.

```mermaid
flowchart TD
 A[Başla] --> B{Stokta ve adet pozitif mi?}
 B -- Hayır --> C[Sipariş reddedilir]
 B -- Evet --> D{Toplam en az 250 TL mi?}
 D -- Evet --> E[Yüzde 10 indirim]
 D -- Hayır --> F[Normal fiyat]
 E --> G[Toplamı yaz]
 F --> G
```

## 3. Döngüler ve koleksiyonlar

Dizi sabit uzunlukludur; List büyüyebilir. Dictionary anahtar üzerinden değer bulur.

```csharp
var fiyatlar = new List<decimal> { 120m, 80m, 50m };
decimal sepet = 0m;
foreach (decimal p in fiyatlar)
    sepet += p;

for (int i = 0; i < fiyatlar.Count; i++)
    Console.WriteLine($"{i + 1}. ürün: {fiyatlar[i]}");

var stok = new Dictionary<string, int> { ["kitap"] = 10 };
if (stok.TryGetValue("kitap", out int kalan))
    Console.WriteLine(kalan);
```

Index sıfırdan başlar. `i <= Count` yazmak son turda geçersiz indekse erişir.

## 4. Metotlar

Metot, tekrar kullanılabilir bir işlemdir. Parametre giriş, return çıkış değeridir. Aşağıdaki kodu yeni console projesine tek başına koyabilirsin.

```csharp
Console.WriteLine(Hesapla(120m, 3));

static decimal Hesapla(decimal fiyat, int adet)
{
    if (fiyat < 0 || adet < 1)
        throw new ArgumentOutOfRangeException();
    decimal tutar = fiyat * adet;
    return tutar >= 250m ? tutar * 0.9m : tutar;
}
```

## 5. Kullanıcı girdisi

```csharp
Console.Write("Adet: ");
if (int.TryParse(Console.ReadLine(), out int adet) && adet > 0)
    Console.WriteLine($"Toplam: {120m * adet}");
else
    Console.WriteLine("Pozitif tam sayı gir.");
```

TryParse dönüşüm başarısız olduğunda exception yerine false döndürür.

## 6. Alıştırma ve çözüm ipucu
- 5 ürün fiyatı tutan liste oluştur, toplam ve ortalamayı hesapla. İpucu: toplam / Count, liste boşsa bölme yapma.
- Sepet tutarı 500 TL üzerinde ise %15, 250 üzerinde %10 indirim uygula. Önce büyük sınırı kontrol et.
- Kullanıcıdan doğru adet gelene kadar while ile tekrar iste.

**Kontrol:** decimal neden para için double'dan uygun? Ondalık tabanlı temsil, birçok parasal kesri daha doğru saklar; yuvarlama politikası yine belirlenmelidir.

Kaynak: [C# dil rehberi](https://learn.microsoft.com/dotnet/csharp/).

---
[Sonraki ders →](02-oop.md) · [İlerleme takibi](../PROGRESS.md)
