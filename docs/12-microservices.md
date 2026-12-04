# 12 — Microservices: monolitten dağıtık sisteme

[🏠 Müfredat](../README.md) · [← Önceki ders](11-auth-jwt.md)

## Monolit ve mikroservis
Monolit tek dağıtım birimidir; modüler monolit içeride sınırları korur. Mikroservisler bağımsız dağıtılabilen, iş yeteneği etrafında bölünmüş servislerdir. Ayrı servis demek otomatik olarak iyi mimari demek değildir; ağ, operasyon ve tutarlılık maliyetleri doğurur.

```mermaid
flowchart LR
 C[İstemci] --> G[Gateway]
 G --> O[Sipariş API]
 G --> B[Katalog API]
 O --> OD[(Sipariş DB)]
 B --> BD[(Katalog DB)]
 O --> Q[Broker]
 Q --> N[Bildirim]
```

## İki API ile uygulama
```bash
dotnet new web -n InventoryApi
dotnet new web -n OrdersApi
```
InventoryApi Program.cs:
```csharp
var app = WebApplication.Create(args);
app.MapGet("/stock/{id:int}", (int id) => new { Id = id, Available = 10 });
app.Run();
```
OrdersApi Program.cs:
```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient("inventory", c =>
{
    c.BaseAddress = new Uri("http://localhost:5051");
    c.Timeout = TimeSpan.FromSeconds(3);
});
var app = builder.Build();
app.MapGet("/availability/{id:int}", async (int id, IHttpClientFactory factory, CancellationToken ct) =>
{
    try
    {
        var result = await factory.CreateClient("inventory")
            .GetFromJsonAsync<Stock>($"/stock/{id}", ct);
        return Results.Ok(result);
    }
    catch (HttpRequestException)
    {
        return Results.StatusCode(503);
    }
    catch (OperationCanceledException) when (!ct.IsCancellationRequested)
    {
        return Results.StatusCode(503);
    }
});
app.Run();
record Stock(int Id, int Available);
```
Ayrı terminallerde `dotnet run --project InventoryApi --urls http://localhost:5051` ve `dotnet run --project OrdersApi --urls http://localhost:5052` çalıştır. /availability/1 çağır, sonra InventoryApi'yi kapat ve tekrar dene. Örnek stok sorgusudur, gerçek rezervasyon yapmaz.

## Dağıtık sistem problemleri
Timeout ağ çağrısını sınırlar. Retry yalnız geçici ve güvenle tekrarlanabilir hatalarda, backoff ve jitter ile yapılır. Circuit breaker sürekli bozulan bağımlılığı bir süre çağırmayı durdurur. Idempotency aynı işlemin iki kez iş etkisi yaratmamasıdır.
Saga birden fazla yerel transaction'ı telafi adımlarıyla koordine eder. Outbox iş kaydı ve olay kaydını aynı DB transaction'ında saklar; ayrı worker olayı yayınlar. Consumer tekrar gelen olayı güvenle işlemelidir. Eventual consistency sistemin bir süre sonra tutarlı hale gelmesini hedefler.

## Alıştırma
Ödeme başarısız olursa stok rezervasyonunu geri alan bir Saga çiz. Sipariş ve katalog servislerinin sahip olduğu alanları listele. Hangi şartlarda modüler monolit daha uygun olur?
Kaynak: [Cloud-native .NET](https://learn.microsoft.com/dotnet/architecture/cloud-native/).


---

## Derinlemesine 1 — Monolit neden kötü olmak zorunda değil?

Bir kitapçı uygulamasında katalog, müşteri, sipariş ve stok aynı process ve veritabanında çalışabilir. Her modülün kendi sınırları varsa bu modüler monolittir. Tek deployment, tek yerel transaction, kolay debug ve düşük işletim maliyeti sunar. Mikroservis ise iş kabiliyeti etrafında bağımsız dağıtılabilir parçalar oluşturur; ekipler bağımsız gelişebilir ve trafik alan bileşen ayrı ölçeklenebilir. Bedeli ağ hataları, veri tutarlılığı, gözlemlenebilirlik, deployment ve operasyon karmaşıklığıdır.

| Gereksinim | Modüler monolit | Mikroservis |
|---|---|---|
| Küçük ekip / yeni ürün | Genellikle daha sade | Yüksek başlangıç maliyeti |
| Tek iş transaction'ı | Yerel DB işlemi kolay | Servisler arası koordinasyon |
| Farklı ölçek ihtiyacı | Tüm uygulama ölçeklenir | Servis bazlı ölçek |
| Bağımsız release | Sınırlar olsa da ortak deployment | Bağımsız deployment mümkün |
| Sorun teşhisi | Yerel çağrı ve log | Dağıtık trace gerekli |

Bounded context, bir iş modelinin ve dilinin geçerli olduğu sınırdır. Katalogdaki Product fiyat ve açıklama taşır; sipariş geçmişindeki OrderLine satış anındaki fiyatı taşır. Aynı "ürün" kelimesinin iki context'te farklı anlamı olabilir. Servis sınırını tablo başına değil iş kabiliyeti, sahiplik ve değişiklik ritmine göre seç. Database-per-service, başka servisin tablolarını doğrudan güncellememe ilkesidir; ayrı fiziksel sunucu şart olmayabilir ancak sahiplik korunmalıdır.

## Derinlemesine 2 — Senkron ve asenkron iletişim

HTTP isteği anlık cevap gerektiğinde kullanılır. gRPC sözleşme tabanlı RPC için seçenek olabilir. Event mesajı geçmişte gerçekleşmiş bir olayı bildirir: OrderCreated. Command ise bir istektir: ReserveStock. Event ile producer'ın tüm consumer'ları bilmesi gerekmez. Asenkron akışta sonucu aynı HTTP isteğinde garanti edemezsin; 202 Accepted ve durum endpoint'i tasarlanabilir.

```mermaid
sequenceDiagram
 participant C as İstemci
 participant O as Orders
 participant I as Inventory
 participant P as Payment
 C->>O: POST order + idempotency key
 O->>I: ReserveStock
 I-->>O: Reserved
 O->>P: AuthorizePayment
 P-->>O: Başarısız
 O->>I: ReleaseReservation
 O-->>C: Sipariş başarısız / durumu
```

Saga yerel transaction ve telafi işlemleri ile iş sürecini yürütür. Telafi, geçmişi fiziksel olarak geri almak değildir; yeni bir iş işlemidir. Ödeme gerçekleşmişse iade ayrı işlemdir ve kendisi de başarısız olabilir. Orchestration merkezî koordinatör, choreography olaylar üzerinden koordinasyon sağlar. Karmaşık choreography bağımlılıkları görünmez kılabilir.

### Transactional outbox

```mermaid
flowchart LR
 A[API] --> B[DB transaction]
 B --> C[(Orders)]
 B --> D[(Outbox)]
 D --> W[Publisher worker]
 W --> Q[Broker]
 Q --> X[Consumer / Inbox]
```

DB kaydı başarılı ama broker publish başarısız olursa olay kaybolabilir. Önce sipariş ve outbox satırını aynı DB transaction'ında kaydet. Worker pending olayları okur, publish confirm sonrası işaretler. Publish başarılı olup işaretleme öncesi crash olursa duplicate oluşabilir. Consumer EventId için benzersiz kayıt (inbox) ve iş değişikliğini aynı transaction içinde yapmalı. Bu yaklaşım "exactly once" sihri değil, at-least-once teslimat üzerinde tekrar güvenli iş etkisi sağlar.

## Derinlemesine 3 — Dayanıklılık ve gözlemlenebilirlik

Timeout sınırsız beklemeyi engeller. Retry yalnız geçici hatalarda ve güvenli tekrar edilebilen işlemlerde kullanılmalı. 400 hatasını tekrar denemek çoğunlukla faydasızdır. Circuit breaker art arda hatalarda bağımlılığı geçici olarak devre dışı bırakır. Bulkhead farklı iş yüklerinin aynı kaynakları tüketip birbirini düşürmesini sınırlar. Retry katmanlarını üst üste koymak yükü katlayabilir.

```csharp
// ASP.NET Core'da Microsoft.Extensions.Http.Resilience paketi gerekir.
builder.Services.AddHttpClient("inventory", client =>
{
    client.BaseAddress = new Uri("http://localhost:5051");
}).AddStandardResilienceHandler(options =>
{
    options.Retry.DisableForUnsafeHttpMethods();
});
```

Bu kayıt .NET HTTP resilience kütüphanesi kullanır. Gerçek üretimde toplam timeout, retry, circuit breaker eşikleri ve endpoint idempotency sözleşmesini belirle; varsayılanları körü körüne kullanma. Inventory yoksa katalog okumak hâlâ mümkün olabilir; ancak stok doğrulanmadan satış tamamlanmış gibi gösterme.

Correlation ID aynı iş akışındaki kayıtları ilişkilendirir; distributed trace ise span'lar üzerinden servis çağrılarının süresini ve neden-sonuç ilişkisini takip eder. OpenTelemetry ile log, metric ve trace topla. API Gateway routing, authentication ve rate limit gibi sınır sorumluluklarını üstlenebilir; tüm iş kurallarını gateway'e koyma.

### Çözümlü tasarım görevi

Sipariş durumu Pending, StockReserved, Confirmed, Rejected olarak düşün. POST /orders ilk aşamada Pending kaydını üretir, outbox'a OrderCreated yazar. Inventory, EventId tekrarlarını ayıklar, stok varsa rezervasyon yapar. Payment başarılıysa Confirmed; başarısızsa ReleaseStock ve Rejected. Her event için OrderId, EventId, zaman ve şema sürümü düşün. Eski consumer yeni alanları tolere edebilmeli; breaking değişiklikte versioning ve geçiş planı gerekir.

### Kontrol soruları

- Mikroservis için neden paylaşımlı tablo yazma sakıncalı? Bağımsız sahipliği, schema değişikliğini ve deployment'ı bağlar.
- HTTP timeout siparişin gerçekleşmediğini kanıtlar mı? Hayır; yanıt kaybolmuş olabilir.
- Saga dağıtık ACID transaction mı? Hayır, yerel işlemler ve iş telafileri.
- Outbox duplicate'i tamamen engeller mi? Hayır; consumer idempotency gerekir.
- Küçük ürün için ilk mimari? Gereksinimler uygunsa modüler monolit.

**Geçiş kriteri:** İki servisi ayrı portlarda çalıştır, birini durdurup hatayı yönet, saga ve outbox akışını çiz ve tekrar siparişin neden tehlikeli olduğunu açıkla.

---
[Sonraki ders →](13-message-brokers.md) · [İlerleme takibi](../PROGRESS.md)
