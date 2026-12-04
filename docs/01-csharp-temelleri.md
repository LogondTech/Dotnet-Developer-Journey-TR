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

## Derinlemesine 1 — Veri tipleri, bellekte davranış ve dönüşümler

C# statik tipli bir dildir. Bir değişkenin tipi derleme sırasında bilinir. Tip, hem izin verilen işlemleri hem verinin temsilini belirler. int 32-bit işaretli tam sayıdır. long daha büyük aralık sunar. float ve double ikilik kayan nokta, decimal ondalık aritmetik için uygundur. Para hesabında decimal kullanmak tek başına yeterli değildir; para birimi ve yuvarlama kuralını da belirle.

```csharp
int a = 5;
int b = 2;
Console.WriteLine(a / b);            // 2 (tam sayı bölmesi)
Console.WriteLine((decimal)a / b);   // 2,5 veya 2.5 (kültüre göre)
Console.WriteLine(a % b);            // 1
decimal price = 19.995m;
Console.WriteLine(Math.Round(price, 2, MidpointRounding.AwayFromZero));
```

Implicit conversion güvenli genişletme için kullanılabilir: int -> long. Explicit cast daraltabilir: (int)3.9m -> 3. Kullanıcı metninde TryParse tercih et. checked bloğu integral taşmada exception üretir.

```csharp
int max = int.MaxValue;
try { Console.WriteLine(checked(max + 1)); }
catch (OverflowException) { Console.WriteLine("Sayı aralık dışında."); }
```

### Null, varsayılan değer ve string

Null bir referansın nesne göstermediğini ifade eder. `int?` Nullable<int> iken `string?` nullable reference type analizidir. `!` null-forgiving operatörü derleyicinin uyarısını bastırır; nesne yaratmaz.

```csharp
string? title = Console.ReadLine();
string normalized = title?.Trim() ?? "";
if (string.IsNullOrWhiteSpace(normalized))
    normalized = "Başlıksız";
Console.WriteLine(normalized.ToUpperInvariant());
```

String immutable'dır. Trim ve Replace yeni string döndürür. Karşılaştırmada teknik anahtarlar için StringComparison.Ordinal veya OrdinalIgnoreCase seç; kullanıcı diline bağlı sıralamada kültür kurallarını değerlendir. Türkçe i/İ özel durumunu unutma. Çok sayıda metin birleştirmesinde StringBuilder ölçüme göre daha uygun olabilir.

## Derinlemesine 2 — Kontrol akışı ve problem çözme

```csharp
decimal total = 550m;
decimal discount = total switch
{
    >= 500m => 0.15m,
    >= 250m => 0.10m,
    _ => 0m
};
Console.WriteLine(total * (1 - discount));
```

Switch kolları sırayla değerlendirilir. En büyük sınırı önce yaz. for genellikle sayaçla, foreach koleksiyonla, while koşulla çalışır. break döngüyü bitirir, continue o turu atlar. Nested loop kullanımında iş yükü çarpılabilir: 100 kitap × 100 müşteri = 10.000 karşılaştırma.

```csharp
int[] numbers = [3, 7, 0, -2, 9];
int sum = 0;
foreach (int n in numbers)
{
    if (n <= 0) continue;
    sum += n;
}
Console.WriteLine(sum); // 19
```

### Koleksiyon seçimi ve temel algoritma

| Yapı | Güçlü taraf | Dikkat |
|---|---|---|
| Array | Sabit uzunluk, indeks erişimi | Boyut değiştirmek yeni dizi ister |
| List<T> | Sıralı büyüyen koleksiyon | Ortadan silmek kaydırma gerektirir |
| Dictionary<TKey,TValue> | Anahtarla ortalama O(1) erişim | Anahtar eşitliği ve hash önemlidir |
| HashSet<T> | Benzersiz öğe / üyelik | Sıralama garantisine dayanma |
| Queue<T> | FIFO | İlk giren ilk çıkar |
| Stack<T> | LIFO | Son giren ilk çıkar |

Big O giriş boyutu büyüdüğünde işlem maliyetinin nasıl büyüdüğünü anlatır. Liste içinde arama O(n), sıralı dizide binary search O(log n), iki iç içe tam döngü O(n²) olabilir. Dictionary erişimi ortalama O(1), en kötü durum farklıdır. Bunlar süre garantisi değil büyüme modelidir.

```csharp
var ids = new HashSet<int>();
foreach (int id in new[] { 1, 2, 1, 3 })
    if (!ids.Add(id)) Console.WriteLine($"Tekrar: {id}");
var queue = new Queue<string>();
queue.Enqueue("Sipariş 1");
queue.Enqueue("Sipariş 2");
Console.WriteLine(queue.Dequeue()); // Sipariş 1
```

## Derinlemesine 3 — Metotlar, scope, generics ve lambda

Bir metot tek işi anlatan isim almalıdır. Local değişken sadece tanımlandığı blokta görünür. Parametreler varsayılan olarak değer üzerinden geçirilir; reference type için referansın kopyası gider. ref mevcut değişkeni, out çıktı değişkenini referansla geçirir. Gereksiz kullanma.

```csharp
Console.WriteLine(Clamp(15, 0, 10)); // 10
Console.WriteLine(FirstOr( Array.Empty<string>(), "Yok"));
static int Clamp(int value, int min, int max)
{
    if (min > max) throw new ArgumentException("min > max");
    return Math.Min(max, Math.Max(min, value));
}
static T FirstOr<T>(IReadOnlyList<T> list, T fallback) =>
    list.Count == 0 ? fallback : list[0];
```

Generic T, farklı tiplerle aynı güvenli kodu kullanmanı sağlar. Delegate bir metot referansını temsil eder. Func giriş ve sonuç, Action yalnız giriş taşır.

```csharp
Func<decimal, decimal> tax = x => x * 1.20m;
Action<string> log = message => Console.WriteLine(message);
log(tax(100m).ToString("F2"));
```

Lambda daha sonra LINQ ve ASP.NET Core endpoint'lerinde karşına çıkacak. Extension method mevcut bir tipe yeni çağrı sözdizimi kazandırabilir; gerçekte static metottur. Enum sabit seçenekleri tip güvenli ifade eder. Tuple küçük geçici birleşik sonuçlar için, record değer odaklı veri taşımak için kullanışlıdır.

## Çözümlü mini proje — Sepet uygulaması

```csharp
var products = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
{
    ["csharp"] = 150m,
    ["sql"] = 100m,
    ["docker"] = 200m
};
var cart = new List<decimal>();
while (true)
{
    Console.Write("Ürün kodu veya bitir: ");
    string? code = Console.ReadLine()?.Trim();
    if (code is null || code.Equals("bitir", StringComparison.OrdinalIgnoreCase)) break;
    if (!products.TryGetValue(code, out decimal price))
    {
        Console.WriteLine("Ürün bulunamadı.");
        continue;
    }
    Console.Write("Adet: ");
    if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
    {
        Console.WriteLine("Adet pozitif olmalı.");
        continue;
    }
    cart.Add(price * qty);
}
decimal total = 0m;
foreach (decimal line in cart) total += line;
decimal final = total >= 250m ? total * 0.90m : total;
Console.WriteLine($"Ara toplam: {total:F2}, ödenecek: {final:F2}");
```

Burada dictionary katalog, list sepet, while kullanıcı akışı, TryParse doğrulama, foreach toplam, ternary indirim hesaplıyor. csharp 2 adet ve sql 1 adet için ara toplam 400, ödenecek 360. Geçersiz ürün veya adet sepete eklenmez.

### Alıştırmalar ve çözümler
- Dizinin en büyüğünü LINQ olmadan bul: ilk değeri max kabul et, foreach içinde daha büyüğünü gördüğünde değiştir; boş diziyi ayrıca ele al.
- Tekrar eden sayıları ayıkla: HashSet<int> kullan veya List içinde Contains ile kontrol et; farkı düşün.
- Palindrom: string'i normalize et, iki uçtan indeksleri karşılaştır; bir fark varsa false.
- Sepet projesine stok ekle: dictionary değerini adet ve fiyat içeren tipe dönüştür; satıştan önce stok yeterli mi kontrol et.

### Çıkış sınavı
1. int / int sonucu neden kesirli değil? Tam sayı bölmesi uygulanır.
2. List ve Dictionary arasında neye göre seçim yaparsın? Sıralı erişim veya anahtarla arama ihtiyacına göre.
3. Nullable uyarısını ! ile kapatmak null riskini çözer mi? Hayır.
4. Bir fonksiyonun dönüş tipi void ise ne anlama gelir? Sonuç değeri döndürmez.
5. O(n²) kod her zaman kötü mü? Hayır; küçük veri ve gerekli algoritma için kabul edilebilir, büyüme ve ölçüm önemlidir.

**Geçiş kriteri:** Boş Program.cs dosyasından kullanıcı girdisi, doğrulama, koleksiyon ve metot içeren sepeti yardım almadan yaz.

---
[Sonraki ders →](02-oop.md) · [İlerleme takibi](../PROGRESS.md)
