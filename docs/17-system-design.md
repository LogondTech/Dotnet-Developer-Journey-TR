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
[Sonraki ders →](18-bitirme-projesi.md) · [İlerleme takibi](../PROGRESS.md)
