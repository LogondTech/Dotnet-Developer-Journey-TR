# 08 — Asenkron programlama: async, await, Task

[🏠 Müfredat](../README.md) · [← Önceki ders](07-linq.md)

> Kodları okuyup geçme. Yeni bir .NET 10 console projesi aç, her bağımsız örneği ayrı ayrı Program.cs içine yazarak dene. Bir örnek önceki değişkenleri kullanıyorsa aynı dosyada devam et.

## 1. Neden asenkron?

Bir kafede kahve hazırlanırken kasiyer sıradaki müşterinin siparişini alabilir. Sunucu da veritabanı veya HTTP yanıtını beklerken başka iş yapabilir. I/O beklemesinde thread'i gereksiz yere bloke etmemek ölçeklenebilirliği artırır.

```csharp
Console.WriteLine("Başladı");
await SiparisBekleAsync();
Console.WriteLine("Bitti");

static async Task SiparisBekleAsync()
{
    await Task.Delay(1000);
    Console.WriteLine("Sipariş hazır");
}
```

Task gelecekte tamamlanacak bir işi temsil eder; Task<T> sonuç da döndürür. await tamamlanmayı asenkron olarak bekler. async otomatik olarak yeni thread açmaz.

## 2. Sıralı ve eşzamanlı bekleme

```csharp
using System.Diagnostics;
var sw = Stopwatch.StartNew();
await Task.Delay(1000);
await Task.Delay(1000);
Console.WriteLine($"Sıralı: {sw.ElapsedMilliseconds} ms");
sw.Restart();
await Task.WhenAll(Task.Delay(1000), Task.Delay(1000));
Console.WriteLine($"Birlikte: {sw.ElapsedMilliseconds} ms");
```

Yaklaşık 2 saniye ve 1 saniye görürsün; gerçek süre sistem yüküne bağlıdır.

```text
Sıralı   : [ A 1sn ][ B 1sn ]  ~2sn
Birlikte : [ A 1sn ]           ~1sn
           [ B 1sn ]
```

## 3. İptal ve hata

```csharp
using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(300));
try
{
    await Task.Delay(2000, cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("İptal edildi");
}
```

ASP.NET Core endpoint'inde CancellationToken parametresini EF ve HTTP çağrılarına aktar. async void yalnızca olay işleyicileri gibi özel durumlarda kullanılır. .Result ve .Wait thread'i bloke edebilir; async zincirini koru. Aynı DbContext üzerinde paralel sorgu çalıştırma.

## 4. CPU-bound ve I/O-bound farkı

Resim işleme gibi CPU işinde CPU tüketilir. Ağ isteğinde süre çoğunlukla beklemedir. Task.Run, ASP.NET Core'da zaten thread pool üzerinde çalışan isteği otomatik olarak hızlandırmaz.

## 5. Alıştırmalar
- Üç bağımsız bekleme işlemini WhenAll ile çalıştır.
- Bir işi iptal et, catch içinde uygun mesajı yazdır.
- Task<int> döndüren stok sorgusu simüle et.

Kaynak: [Asynchronous programming](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/).

---
[Sonraki ders →](09-http-web-api.md) · [İlerleme takibi](../PROGRESS.md)
