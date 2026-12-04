# 17 — System Design: ölçek, güvenilirlik ve mimari

[🏠 Müfredat](../README.md) · [← Önceki ders](16-azure-cloud.md)

## Problemden tasarıma
Önce fonksiyonel gereksinimler (kitap ara, sipariş ver), sonra fonksiyonel olmayanlar (gecikme, erişilebilirlik, güvenlik, tutarlılık) belirlenir. Saniyede istek (RPS), veri büyümesi ve yoğun saatler tasarımın girdisidir.

Örnek: 86.400 günlük istek ortalama 1 RPS demektir. Trafik yoğun saatte 20 kat artarsa 20 RPS tasarım varsayımı kullanılabilir. Gerçek ölçümle doğrula. Ortalama gecikmenin yanında p95/p99 izle.

```mermaid
flowchart LR
 U[İstemciler] --> L[Load Balancer]
 L --> A[API 1]
 L --> B[API 2]
 A --> C[(Cache)]
 B --> C
 A --> D[(Primary DB)]
 B --> D
 D --> R[(Read replica)]
 A --> Q[Queue]
 Q --> W[Worker]
```

## Tasarım parçaları
Load balancer trafiği sağlıklı örneklere dağıtır. Dikey ölçek daha güçlü sunucu; yatay ölçek daha fazla örnektir. Stateless API yatay ölçeklemeyi kolaylaştırır. Cache-aside: önce cache'e bak, yoksa DB'den al, TTL ile cache'e koy. Fiyat ve stok gibi değişen verilerde geçersizleştirme stratejisi gerekir.
Queue yoğun işleri zamana yayar, fakat sınırsız kuyruk gecikmeyi büyütür; backpressure gerekir. Read replica gecikmeli olabilir. Sharding veri bölümlendirmedir ve operasyon karmaşıklığı getirir; önce ölç ve indeksleri iyileştir.
CAP, ağ bölünmesi olduğunda tutarlılık ve erişilebilirlik arasında seçim yapılması gerektiğini söyler; her koşulda üç özellikten ikisini seç gibi basitleştirme doğru değildir.

## .NET içinde cache örneği
Yeni web projesi Program.cs:
```csharp
using Microsoft.Extensions.Caching.Memory;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMemoryCache();
var app = builder.Build();
app.MapGet("/catalog", (IMemoryCache cache) =>
    cache.GetOrCreate("catalog:v1", entry =>
    {
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
        return new[] { "C#", "SQL" };
    }));
app.Run();
```
Bu process içi cache'dir. Çoklu replica için tutarlılık ve cache stampede problemini değerlendir; Redis gibi paylaşımlı çözüm gerekebilir.

## Güvenilirlik
SLO hedefi, SLI ölçülen göstergedir. 30 günlük %99.9 erişilebilirlik yaklaşık 43.2 dakika hata bütçesi demektir. Log, metric ve trace birlikte izlenebilirlik sağlar. RPO kabul edilebilir veri kaybı, RTO kabul edilebilir kurtarma süresidir; restore tatbikatı yap.

## Alıştırma
1000 RPS katalog ve 50 RPS sipariş için tasarım çiz. DB kapandığında hangi işlemler devam etmeli? Çift siparişi idempotency key ile nasıl önlersin? Her seçimin maliyetini yaz.
Kaynak: [Azure Architecture Center](https://learn.microsoft.com/azure/architecture/).


---

## Derinlemesine 1 — Bir sistem tasarım mülakatı nasıl çözülür?

Önce belirsizliği azalt. Kitapçı sistemi kullanıcı sayısı, arama şekli, sipariş doğruluğu, stok tutarlılığı, ödeme, coğrafya ve güvenlik gereksinimlerini sorar. Tüm özellikleri aynı anda optimize etme. Fonksiyonel gereksinim "kitap arama"; non-functional "p95 arama gecikmesi 300 ms altında" gibi ölçülebilir hedeftir.

### Kapasite hesabı

Varsayalım 100.000 günlük aktif kullanıcı kişi başı 20 katalog isteği ve 1 sipariş denemesi yapıyor.

| Kalem | Hesap | Sonuç |
|---|---|---|
| Katalog günlük | 100.000 × 20 | 2.000.000 |
| Katalog ortalama RPS | 2.000.000 / 86.400 | ~23.15 |
| Katalog 10 kat peak | 23.15 × 10 | ~232 |
| Sipariş ortalama RPS | 100.000 / 86.400 | ~1.16 |
| Sipariş 10 kat peak | 1.16 × 10 | ~12 |
| Katalog 2 KB yanıt | 2.000.000 × 2 KB | ~4 GB/gün |

Bunlar varsayımlı tahminler, gerçek benchmark değildir. Trafik dağılımı, cache hit, header ve compression hesaba göre değişir. Little's Law kararlı sistemde ortalama concurrency ≈ throughput × ortalama latency; 200 RPS ve 0.2 sn -> yaklaşık 40 eşzamanlı işlem. p95'i ortalama yerine koyma.

```mermaid
flowchart TD
 U[Web / Mobile] --> LB[Reverse proxy / LB]
 LB --> A[Stateless API]
 A --> RC[(Redis cache)]
 A --> DB[(Primary SQL DB)]
 DB --> R[(Read replica)]
 A --> OB[(Outbox)]
 OB --> Q[Broker]
 Q --> W[Worker]
 A --> S[Object storage / CDN]
```

## Derinlemesine 2 — Cache, consistency ve partition

Cache-aside okuma: cache'e bak, miss olursa DB'den çek, TTL ile yaz. Yazma: DB commit sonrası cache invalidation. Arada yarış durumu olabilir; eski değerin cache'e geri yazılması ihtimalini düşün. TTL stale verinin ne kadar kalabileceğini sınırlar, anlık doğruluk garantisi değildir. Fiyat ve stok gibi kritik kuralları sipariş anında güvenilir DB'den doğrula. Cache stampede aynı popüler key'in süresi dolunca birçok isteğin aynı anda DB'ye gitmesidir; per-key koordinasyon, jitter, stale-while-revalidate gibi yaklaşımlar değerlendir.

| Veri | Tutarlılık ihtiyacı |
|---|---|
| Kitap açıklaması | Kısa süre stale kabul edilebilir |
| Arama indeksi | Eventual consistency olabilir |
| Satın alma fiyatı | Yetkili kaynaktan doğrula |
| Stok düşümü | Atomik iş kuralı |
| Sipariş durumu | İş sürecinin açık durum modeli |

CAP ağ partition'ı sırasında consistency ve availability hedefleri arasındaki gerilimi anlatır. Consistency burada belirli güçlü tutarlılık anlamındadır; ACID consistency ile aynı değildir. Read replica gecikmeli olabilir, yazdıktan hemen sonra eski veri okuyabilirsin. Read-your-writes ihtiyacı varsa primary veya uygun tutarlılık mekanizması kullan. Sharding veriyi bir anahtar üzerinden farklı bölümlere dağıtır; hot key, resharding, cross-shard sorgu ve transaction maliyetini düşün.

### Rate limit lab

```csharp
using System.Threading.RateLimiting;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddFixedWindowLimiter("catalog", x =>
    {
        x.PermitLimit = 10;
        x.Window = TimeSpan.FromSeconds(10);
        x.QueueLimit = 0;
    });
});
var app = builder.Build();
app.UseRateLimiter();
app.MapGet("/catalog", () => "OK").RequireRateLimiting("catalog");
app.Run();
```

Bu basit lab tek süreçte ortak limiter'dır, kullanıcı başına veya cluster genelinde limit değildir. Gerçek API'de partitioned limiter ile güvenilir kullanıcı kimliği/anahtar ve çoklu replica politikası düşün. Retry-After ve adil limit stratejisi istemciye yardımcı olur. Reverse proxy arkasında istemci IP'sini güvenilmeyen header'dan alma.

## Derinlemesine 3 — Sipariş idempotency ve hatalar

```mermaid
sequenceDiagram
 participant C as Client
 participant A as API
 participant D as Database
 C->>A: POST order, key K
 A->>D: TX: unique key + stock update + order
 D-->>A: Commit
 Note over C,A: Yanıt ağda kaybolabilir
 C->>A: POST order, aynı K
 A->>D: Aynı key ve request hash'i bul
 D-->>A: Önceki sonuç
 A-->>C: Aynı sipariş kimliği
```

Idempotency key'i kullanıcı/tenant ve işlem kapsamıyla ilişkilendir. Aynı key farklı body ile gelirse conflict dön. Benzersiz DB constraint yarış durumunu önlemeli. Request hash güvenli canonicalization ister. Sonucu saklama süresi ve hata senaryoları ürün sözleşmesiyle belirlenir. Stok, sipariş ve outbox tek yerel transaction'da olabilir. Harici ödeme için sağlayıcının idempotency sözleşmesini kullan.

### Gözlemlenebilirlik, SLO ve felaket kurtarma

RED metrikleri Rate, Errors, Duration; USE kaynaklar için Utilization, Saturation, Errors. p95 300 ms demek ölçümlerin %95'inin 300 ms veya altında olduğu anlamına gelir. Ortalama tail latency'yi saklayabilir. 30 gün × 24 saat × 60 dk × %0.1 = 43.2 dakika hata bütçesi. SLI nasıl ölçülür, hangi istekler kapsamda, planlı bakım dahil mi tanımla. RPO veri kaybı toleransı, RTO kurtarma süresi hedefidir. Yedekten restore yapmadan kurtarma garantisi verme.

### Sınav ve portföy görevi

Tasarım dokümanında gereksinimler, kapasite varsayımları, API sözleşmesi, ER diyagramı, bileşen diyagramı, sipariş sequence'i, hata senaryosu, güvenlik, maliyet ve alternatifleri yaz. İlk sürümde tek DB + modüler API neden yeterli olabilir? Sonraki darboğaz ölçümüne göre index/cache/replica/broker ekle. Load test yalnız kendi izinli lab'ında yapılmalı.

**Geçiş kriteri:** 30 dakikada bir kitapçı mimarisini çiz, hesaplarını göster, stok tutarlılığı ve cache stale riskini açıklayabil, bir hata senaryosu için recovery planı yaz.

---
[Sonraki ders →](18-bitirme-projesi.md) · [İlerleme takibi](../PROGRESS.md)
