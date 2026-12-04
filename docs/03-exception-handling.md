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
[Sonraki ders →](04-testing-debugging.md) · [İlerleme takibi](../PROGRESS.md)
