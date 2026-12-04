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

## Derinlemesine 1 — Process, thread, Task ve I/O

Thread işletim sisteminin çalıştırdığı yürütme akışıdır. Task ise tamamlanması beklenen bir işi temsil eder; bir Task mutlaka bir thread değildir. HTTP isteği veya disk okuma beklerken işletim sistemi tamamlanma bildirimi sağlayabilir. Bu sırada thread başka bir iş çalıştırabilir. async/await derleyicinin bir state machine üretmesini sağlar; await edilen iş tamamlanmadıysa metot kontrolü çağırana bırakır, tamamlanınca devam eder.

```mermaid
sequenceDiagram
 participant R as İstek
 participant T as Thread pool
 participant D as DB
 R->>T: API çalıştır
 T->>D: Async sorgu
 Note over T: Başka isteklere dönebilir
 D-->>T: Sorgu tamamlandı
 T-->>R: Devam et ve yanıtla
```

```csharp
Console.WriteLine("A");
Task<int> operation = GetStockAsync();
Console.WriteLine("B");
int stock = await operation;
Console.WriteLine($"D: {stock}");
static async Task<int> GetStockAsync()
{
    Console.WriteLine("C1");
    await Task.Delay(300);
    Console.WriteLine("C2");
    return 10;
}
```

Olası normal çıktı A, C1, B, C2, D:10. Metot çağrıldığı anda ilk tamamlanmamış await'e kadar senkron çalışır; async anahtar kelimesi tek başına paralel başlatma garantisi vermez.

## Derinlemesine 2 — Sıralı, eşzamanlı, paralel ve sınırlı iş yükü

İki bağımsız ağ çağrısını başlatıp birlikte beklemek toplam gecikmeyi azaltabilir:

```csharp
Task<string> catalog = ReadAsync("Katalog", 400);
Task<string> shipping = ReadAsync("Kargo", 600);
string[] responses = await Task.WhenAll(catalog, shipping);
Console.WriteLine(string.Join(", ", responses));
static async Task<string> ReadAsync(string name, int ms)
{
    await Task.Delay(ms);
    return name;
}
```

Sonuç dizisi giriş sırasını korur; işler farklı sırada bitebilir. Biri fault olursa WhenAll tüm işler tamamlandıktan sonra fault olur. await genellikle bir exception'ı yeniden fırlatır; Task.Exception üzerinden aggregate ayrıntısı incelenebilir. WhenAny ilk biten Task'i verir; sonucu almak için o Task'i de await et.

1000 çağrıyı aynı anda başlatmak karşı sistemi veya connection pool'u zorlayabilir. Sınırlı eşzamanlılık:

```csharp
using var gate = new SemaphoreSlim(4);
var ids = Enumerable.Range(1, 12);
var jobs = ids.Select(async id =>
{
    await gate.WaitAsync();
    try
    {
        await Task.Delay(100);
        return id * 2;
    }
    finally { gate.Release(); }
});
int[] results = await Task.WhenAll(jobs);
Console.WriteLine(string.Join(",", results));
```

Gate aynı anda en fazla 4 işin kritik bölgeye girmesini sağlar. Çok büyük veya sonsuz akışlarda tüm Task'leri bir anda oluşturmak yerine bounded Channel veya Parallel.ForEachAsync değerlendir. CPU-bound işte paralellik işlemci çekirdeklerinden yararlanabilir; sınırsız paralellik performansı kötüleştirebilir.

## Derinlemesine 3 — İptal, timeout ve hata

CancellationToken işin iptal edilmesini talep eder; çalışan kod token'ı işbirliğiyle gözlemler. Timeout belirli süre sonra iptal isteği başlatabilir. İptal ile iş kuralı hatasını ayır.

```csharp
using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(200));
try { await ProcessAsync(cts.Token); }
catch (OperationCanceledException) when (cts.IsCancellationRequested)
{ Console.WriteLine("Bekleme iptal edildi."); }
static async Task ProcessAsync(CancellationToken ct)
{
    ct.ThrowIfCancellationRequested();
    await Task.Delay(1000, ct);
}
```

ASP.NET Core endpoint parametresindeki CancellationToken genellikle RequestAborted ile ilişkilidir. Veritabanı sorgusu, HTTP ve bekleme çağrılarına ilet. İstemci bağlantısı kesildi diye tamamlanmış bir ödeme veya siparişi geri alınmış varsayma; işlemin sınırını ve idempotency politikasını tasarla.

### HttpClient kullanımı

```csharp
// Web projesinde Program.cs
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient("catalog", client =>
{
    client.BaseAddress = new Uri("http://localhost:5051");
    client.Timeout = TimeSpan.FromSeconds(3);
});
var app = builder.Build();
app.MapGet("/proxy", async (IHttpClientFactory factory, CancellationToken ct) =>
{
    var client = factory.CreateClient("catalog");
    using var response = await client.GetAsync("/books", ct);
    return response.IsSuccessStatusCode
        ? Results.Text(await response.Content.ReadAsStringAsync(ct), "application/json")
        : Results.StatusCode(502);
});
app.Run();
```

Katalog servisi çalışıyor olmalı. Factory handler'ları yönetir; her çağrıda gelişigüzel new HttpClient oluşturup dispose etmek socket sorunlarına neden olabilir. Harici hata, timeout ve iptali gerçek uygulamada ayrı ele al; response body boyutunu ve güvenilmeyen içeriği de kontrol et.

### Race condition

`counter++` oku-artır-yaz işlemlerinden oluşur; birden fazla thread aynı anda yaparsa artış kaybolabilir. Interlocked.Increment atomik sayaç güncellemesi sağlar. lock kısa senkron kritik bölgeler içindir; lock içinde await yapılamaz. Asenkron koordinasyonda SemaphoreSlim düşünülebilir. Aynı EF DbContext örneği thread-safe değildir; eşzamanlı işlemler ayrı context/scope ister.

### Çözümlü uygulama ve kontrol soruları

- Bir saniyelik üç bağımsız Task.Delay'i sırayla ve WhenAll ile ölç. Yaklaşık 3 saniye ve 1 saniye; ölçüm garanti değildir.
- 10 işi en fazla 2 eşzamanlılıkla çalıştır: gate kapasitesini 2 yap.
- API'de CancellationToken'u çağırılan tüm async I/O metotlarına geçir.
- Neden .Result kötü olabilir? Thread bloke eder; bazı senkronizasyon bağlamlarında deadlock, sunucuda thread pool starvation riski.
- async void neden sakıncalı? Çağıran await edemez, hata ve tamamlanma yönetimi farklıdır.
- WhenAll sıralı mı? Hayır, verilen Task'lerin tümünü bekler; başlatma şekli ayrı konudur.

**Geçiş kriteri:** Async I/O, timeout, iptal, eşzamanlılık sınırı ve shared-state yarışını kendi kodunla göster; Task ile thread'i karıştırma.

---
[Sonraki ders →](09-http-web-api.md) · [İlerleme takibi](../PROGRESS.md)
