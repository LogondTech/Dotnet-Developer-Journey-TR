# 03 — Exception handling: hataları yönetmek

[🏠 Müfredat](../README.md) · [← Önceki ders](02-oop.md)

> Kodları okuyup geçme. Yeni bir .NET 10 console projesi aç, her bağımsız örneği ayrı ayrı Program.cs içine yazarak dene. Bir örnek önceki değişkenleri kullanıyorsa aynı dosyada devam et.

## 1. Hata türleri

Derleme hatası kodun kurallara uymamasıdır. Runtime hatası çalışırken oluşur (dosya bulunamadı gibi). Mantık hatası program çalışsa da yanlış sonuç vermesidir.

```csharp
try
{
    int adet = int.Parse("abc");
    Console.WriteLine(adet);
}
catch (FormatException ex)
{
    Console.WriteLine($"Geçersiz sayı: {ex.Message}");
}
finally
{
    Console.WriteLine("İşlem sonlandı.");
}
```

try riskli işlemi, catch belirli exception türünü, finally temizlik işlemini kapsar. finally normal akışta da exception akışında da çalışır (zorla süreç sonlandırma gibi durumlar hariç).

```mermaid
flowchart TD
 A[try] --> B{Exception oluştu mu?}
 B -- Hayır --> D[finally]
 B -- Evet --> C{Uygun catch var mı?}
 C -- Evet --> E[catch]
 E --> D
 C -- Hayır --> F[finally ve üst katmana yayılma]
```

## 2. Doğru yaklaşım

Beklenen geçersiz girdide TryParse kullan. Program sözleşmesi ihlal edildiğinde anlamlı exception fırlat. Geniş catch ile hatayı yutma.

```csharp
static decimal Tutar(decimal fiyat, int adet)
{
    if (adet <= 0)
        throw new ArgumentOutOfRangeException(nameof(adet), "Adet pozitif olmalı");
    return fiyat * adet;
}
```

`throw;` catch içinde orijinal stack trace'i korur; `throw ex;` kullanma. Stack trace hataya giden çağrı yolunu gösterir. Kullanıcıya teknik ayrıntı veya gizli bilgi döndürme.

## 3. Kaynak yönetimi

```csharp
using var reader = new StreamReader("kitaplar.txt");
Console.WriteLine(reader.ReadToEnd());
```

using scope bittiğinde Dispose çağırır. Asenkron kaynaklar için await using kullanılabilir.

## 4. ASP.NET Core'da hata yönetimi

Merkezi exception handler ve ProblemDetails ile tutarlı HTTP hatası üret. Geçersiz istek 400, bulunamayan kaynak 404, beklenmeyen sunucu hatası 500. Her hatayı 200 olarak dönme. Log'a correlation ID ekle; parola/token yazma.

## 5. Alıştırmalar
- Dosya bulunamadığında FileNotFoundException yakala.
- Negatif adet hatasını ayrı, geçersiz metni ayrı ele al.
- Bir exception'ı hiçbir işlem yapmadan yakalamanın neden tehlikeli olduğunu açıkla.

Kaynak: [Exceptions](https://learn.microsoft.com/dotnet/csharp/fundamentals/exceptions/).


---

## Derinlemesine — Hatanın kaynağını bulmak

Hata olduğunda ilk iş hatayı saklamak değil, sınıflandırmaktır. Geçersiz müşteri girdisi normal bir senaryo olabilir; veritabanının bağlantı kuramaması altyapı hatasıdır; NullReferenceException çoğu zaman kodun varsayımının yanlış olduğunu gösterir. Uygulama her hatayı aynı şekilde ele almamalı.

| Durum | Tercih |
|---|---|
| Kullanıcı "abc" adet girdi | TryParse / validation |
| Metoda negatif adet verildi | ArgumentOutOfRangeException |
| Sipariş kapalıyken ekleme yapıldı | InvalidOperationException veya domain sonucu |
| Dosya bulunamadı | FileNotFoundException ele al veya üst katmana bırak |
| İstek iptal edildi | CancellationToken, OperationCanceledException |
| Harici sistem geçici başarısız | Sınırlı retry, timeout, log |

### Exception propagation

```csharp
try { Checkout(); }
catch (InvalidOperationException e)
{
    Console.WriteLine(e.Message);
    Console.WriteLine(e.StackTrace);
}
static void Checkout() => ValidateStock();
static void ValidateStock() => throw new InvalidOperationException("Stok yetersiz.");
```

ValidateStock fırlattığında normal çağrı akışı kesilir; CLR uygun catch arar. Checkout içinde yakalanmazsa üst çağırana çıkar. Stack trace hangi metot zincirinde sorun yaşandığını gösterir; log okuyarak en içteki sebebi ve kendi kodundaki ilk ilgili satırı bul.

### Doğru loglama ve rethrow

```csharp
try
{
    File.ReadAllText("orders.txt");
}
catch (IOException ex)
{
    Console.Error.WriteLine($"Dosya işlemi başarısız: {ex.GetType().Name}");
    throw; // orijinal stack trace korunur
}
```

Catch içine her seferinde log koyup yeniden fırlatmak aynı hatayı birçok kez loglatabilir. Merkezi sınırda loglama iyi varsayılandır. Exception içine hassas veri koyma. Özel exception yazarken iş alanında anlamlı bir ayrım gerekiyorsa kullan; her hata için yeni tip oluşturma.

### Result yaklaşımı

Beklenen iş kuralı ihlallerini exception yerine sonuç tipiyle ifade etmek de mümkündür.

```csharp
var result = Reserve(5, 8);
Console.WriteLine(result.Error ?? "Başarılı");
static ReservationResult Reserve(int available, int requested)
{
    if (requested <= 0) return new(false, "Adet pozitif olmalı.");
    if (requested > available) return new(false, "Yetersiz stok.");
    return new(true, null);
}
record ReservationResult(bool Success, string? Error);
```

Bu basit result modeli her projede zorunlu değildir. Amacı çağırana beklenen sonucu açıkça bildirmektir. Altyapı hatalarını yok sayma. HTTP sınırında validation 400, bulunamadı 404, stok çakışması 409 olarak modellenebilir.

### Dispose ve kaynak temizliği

Garbage collector erişilemeyen managed nesneleri toplar; dış kaynakların ne zaman kapatılacağını garanti etmez. FileStream, StreamReader ve DbConnection gibi IDisposable nesneleri using ile kapat. Aşağıdaki iki şekil benzer yaşam süresi sağlar:

```csharp
using (var writer = new StreamWriter("orders.txt"))
{
    writer.WriteLine("Order 42");
}
using var reader = new StreamReader("orders.txt");
Console.WriteLine(reader.ReadToEnd());
```

Writer blok sonunda kapatılır. Reader bulunduğu scope sonunda kapatılır. using, exception oluşsa da temizliğin yapılmasını sağlar; süreç zorla sonlanırsa garanti değildir.

### ASP.NET Core ProblemDetails lab

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
var app = builder.Build();
app.UseExceptionHandler();
app.MapGet("/bad", () => Results.Problem(
    statusCode: 400, title: "Geçersiz istek"));
app.MapGet("/failure", () => ThrowFailure());
app.Run();
static string ThrowFailure() => throw new InvalidOperationException("İç hata");
```

Bu dosyayı yeni web projesinde dene. /failure 500 üretmeli; gerçek uygulamada ayrıntılı stack trace'i istemciye açmamalısın. Log ve correlation ID ile sunucudaki kayda git.

### Çözümlü egzersiz
Dosyadan sayı okuyan metodun dosya yoksa false, format yanlışsa false vermesini sağla:
```csharp
static bool TryReadCount(string path, out int count)
{
    count = 0;
    try
    {
        return int.TryParse(File.ReadAllText(path), out count);
    }
    catch (FileNotFoundException) { return false; }
    catch (DirectoryNotFoundException) { return false; }
}
```
Yetki hatası gibi beklenmeyen durumları burada yutmuyoruz. Çağıran katman bunları yönetir. Dosyadan negatif değer gelirse iş kuralı ayrıca kontrol edilmelidir.

**Geçiş kriteri:** Validation, exception, Result ve HTTP hata kodlarının hangi problemde kullanıldığını ayırt edebil; boş catch yazmadan hatayı teşhis et.

---
[Sonraki ders →](04-testing-debugging.md) · [İlerleme takibi](../PROGRESS.md)
