# 18 — Bitirme projesi: Shop API ve portföy

[🏠 Müfredat](../README.md) · [← Önceki ders](17-system-design.md)

## Hedef
Bir kitapçı için gerçekçi ama küçük bir API geliştir. Önce modüler monolit, sonra gerekirse ayrı servis. C# kuralları, DI, EF Core, JWT, test, Docker ve gözlemlenebilirliği birleştir.

```mermaid
flowchart TD
 C[İstemci] --> A[Shop.Api]
 A --> S[Application servisleri]
 S --> D[Domain kuralları]
 S --> I[Infrastructure / EF Core]
 I --> DB[(Veritabanı)]
 T[Testler] --> D
```

## Proje iskeleti
```bash
dotnet new sln -n Shop
dotnet new webapi -n Shop.Api
dotnet new classlib -n Shop.Domain
dotnet new classlib -n Shop.Application
dotnet new classlib -n Shop.Infrastructure
dotnet new xunit -n Shop.Tests
dotnet sln add Shop.Api Shop.Domain Shop.Application Shop.Infrastructure Shop.Tests
dotnet add Shop.Application reference Shop.Domain
dotnet add Shop.Infrastructure reference Shop.Application Shop.Domain
dotnet add Shop.Api reference Shop.Application Shop.Infrastructure
dotnet add Shop.Tests reference Shop.Domain
```
Domain katmanında framework bağımsız iş kuralları bulunur. Application use case'leri koordine eder. Infrastructure veri ve harici servis adaptörleri, API HTTP giriş noktasıdır. Küçük projede katman sayısını ihtiyaçla dengele.

Shop.Domain içine Order.cs:
```csharp
namespace Shop.Domain;
public class Order
{
    private readonly List<OrderLine> lines = [];
    public IReadOnlyList<OrderLine> Lines => lines.AsReadOnly();
    public decimal Total => lines.Sum(x => x.UnitPrice * x.Quantity);
    public void Add(int bookId, decimal price, int quantity)
    {
        if (bookId <= 0 || price <= 0 || quantity <= 0)
            throw new ArgumentOutOfRangeException();
        lines.Add(new OrderLine(bookId, price, quantity));
    }
}
public record OrderLine(int BookId, decimal UnitPrice, int Quantity);
```
Shop.Tests içine OrderTests.cs:
```csharp
using Shop.Domain;
using Xunit;
public class OrderTests
{
    [Fact]
    public void Total_SumsLines()
    {
        var order = new Order();
        order.Add(1, 100m, 2);
        order.Add(2, 50m, 1);
        Assert.Equal(250m, order.Total);
    }
    [Fact]
    public void Add_RejectsZeroQuantity()
    {
        var order = new Order();
        Assert.Throws<ArgumentOutOfRangeException>(() => order.Add(1, 10m, 0));
    }
}
```
dotnet test ile çalıştır. Bu başlangıç domain modelidir, tamamlanmış e-ticaret sistemi değildir.

## İş listesi ve kabul kriterleri
| Aşama | Bitti sayılma koşulu |
|---|---|
| Katalog | GET/POST/PUT/DELETE, doğrulama, sayfalama |
| Veri | Migration, ilişkiler, SQL parametreleri |
| Sipariş | Pozitif adet, sunucudan fiyat, atomik stok kontrolü |
| Kimlik | JWT doğrulama, rol ve sahiplik kontrolü |
| Test | Başarı, sınır, geçersiz istek ve entegrasyon |
| Docker | Temiz ortamda image build ve API çalıştırma |
| CI | dotnet restore/build/test otomatik çalışır |
| Dokümantasyon | Kurulum, HTTP örnekleri, mimari diyagram |

Sipariş oluştururken istemcinin fiyatına güvenme. Stok güncellemesi ve sipariş kaydı transaction ile ele alınmalı; aynı isteğin tekrarını idempotency anahtarıyla yönet. Gerçek ödeme yerine simülasyon kullan.

## Portföy ve mülakat
README'de problem, mimari, kurulum, test komutları, ekran görüntüsü, örnek istek ve bilinen sınırlamaları göster. Şu soruları kendi cümlelerinle cevapla: scoped neden DbContext için uygundur? async thread açar mı? JWT'de imza ne sağlar? Mikroservis yerine neden monolit seçtin? N+1'i nasıl bulursun?

## Son görev
Projenin ilk sürümünü yayınla; testleri ve README'yi bir arkadaşın sıfırdan çalıştırabilecek şekilde düzenle. Sonra cache veya message broker ekleyip önceki sürümle kıyasla.
Kaynak: [Modern web apps architecture](https://learn.microsoft.com/dotnet/architecture/modern-web-apps-azure/).


---

## Derinlemesine — Projeyi gerçek iş gibi geliştir

Bitirme projesinin amacı kodu kopyalamak değil, gereksinimden çalışan API'ye kadar bütün yolu kendi başına tamamlamaktır. Eğitim deposundaki örnek projeler bir başlangıçtır. Kapsam: kitap katalogu, stok, sipariş, müşteri yetkisi, test, yerel deployment. Gerçek para, kart verisi ve müşteri kişisel verisi kullanma.

### Gereksinim ve kabul kriterleri

| ID | Kullanıcı hikâyesi | Kabul kriteri |
|---|---|---|
| US01 | Müşteri katalogu listeler | GET 200, filtre ve sayfalama |
| US02 | Admin kitap oluşturur | geçerli istek 201, validation 400 |
| US03 | Müşteri sipariş verir | pozitif adet, güncel fiyat ve stok |
| US04 | Müşteri kendi siparişini görür | yetkili 200, yabancı kaynak gizlenir |
| US05 | Aynı isteği tekrar gönderir | aynı key tek sipariş, farklı body conflict |
| US06 | Operatör hatayı araştırır | correlation ID, log, health check |
| US07 | Geliştirici temiz ortamda kurar | README, restore/build/test, Docker |

```mermaid
erDiagram
 BOOK ||--o{ ORDER_LINE : sold_as
 CUSTOMER ||--o{ ORDERS : owns
 ORDERS ||--|{ ORDER_LINE : includes
 ORDERS ||--o{ OUTBOX : creates
```

OrderLine satış anındaki fiyatı saklar. Order idempotency key ve owner subject gibi alanlara sahip olabilir. Books stock non-negative, PriceCents positive. Outbox EventId unique. Para hesapları için integer alt birim veya sağlayıcıya uygun decimal ve yuvarlama kuralı seç. Birden fazla para birimini gelişigüzel toplama.

### API sözleşmesi

| Metot ve yol | İstek | Sonuç |
|---|---|---|
| GET /books | page, pageSize, search | 200 + liste |
| GET /books/{id} | id | 200 / 404 |
| POST /books | title, price, stock | 201 / 400 / 403 |
| POST /orders | bookId, quantity + idempotency header | 201 / 400 / 409 |
| GET /orders/{id} | id | 200 / 401 / 404 |
| GET /health/live | - | 200 |

Örnek sipariş body: `{"bookId":1,"quantity":2}`. İstemci fiyat göndermez; API katalogdan alır. Idempotency-Key istemci tarafından oluşturulan benzersiz işlem anahtarıdır. Aynı müşteri, aynı key ve aynı istek yeniden gelirse önceki sonucu dön. Aynı key farklı istekle gelirse conflict. Bu production davranışlarının tümü ilk örnek projede mevcut olmayabilir; kabul kriterleri geliştirme hedefidir.

## Uygulama sırası ve iş paketleri

1. Domain: Pricing ve Order kurallarını sınıflarla yaz. Negatif değer, boş sepet, indirim sınırı testleri.
2. Application: CreateOrder use case, katalog ve persistence sözleşmeleri, sonuç türleri.
3. Infrastructure: EF Core SQLite ile başlayıp migration, unique constraint, transaction.
4. API: DTO, validation, HTTP status, ProblemDetails, JWT ve policy.
5. Integration tests: geçerli POST, invalid body, not found, yetki, duplicate ve concurrency.
6. Docker ve CI: clean restore, build, test, image build.
7. Gözlemlenebilirlik: structured log, health check, request süreleri.
8. İleri uzantı: Outbox ve consumer; önceki sürümle karşılaştır. Kubernetes/Azure opsiyonel.

### Transaction algoritması (tasarım)

```mermaid
flowchart TD
 A[CreateOrder] --> B{Kimlik ve girdi geçerli mi?}
 B -- Hayır --> C[401 veya 400]
 B -- Evet --> D{Aynı idempotency key var mı?}
 D -- Evet --> E[Önceki yanıt veya conflict]
 D -- Hayır --> F[DB transaction başlat]
 F --> G{Stok atomik düşüldü mü?}
 G -- Hayır --> H[Rollback + 409]
 G -- Evet --> I[Sipariş + order line + outbox]
 I --> J[Commit]
 J --> K[201 Created]
```

Read check ve update arasındaki yarışa dikkat. Koşullu UPDATE veya concurrency token kullan. Aynı key için benzersiz constraint, yarışta DB exception'ını uygun şekilde ele al. Başarısız transaction sonrasında aynı context'teki tracked entity'lerin durumuna dikkat et. Dış ödeme çağrısını uzun DB transaction'ı içinde tutma; ayrı durum ve telafi akışı tasarla.

### Test senaryosu matrisi

| Test | Beklenen |
|---|---|
| 2 × 150 TL | 300 TL |
| Adet 0 | 400 / domain validation |
| Kitap yok | 404 |
| Stok 1, adet 2 | 409, stok aynı |
| İki kullanıcı son ürünü ister | En fazla biri başarılı |
| Aynı kullanıcı/key/body iki kez | Tek sipariş |
| Aynı key farklı body | Conflict |
| Token yok | 401 |
| Admin olmayan katalog yazımı | 403 |
| Başkasının siparişi | 404 veya 403 politikaya göre |
| DB bağlantı sorunu | Uygun hata, secret yok |
| Container restart | Kalıcı DB verisi korunur |

### Portföy teslimi

README'ye gerçek kurulum komutları, örnek HTTP istekleri, mimari kararlar, test durumu ve sınırlamaları yaz. Ekran görüntüsü veya API yanıtı kendin çalıştırıp al. ADR (Architecture Decision Record) örneği: "İlk sürüm modüler monolit — küçük ekip, tek transaction, düşük operasyon maliyeti; servis ayrımı için ölçüm bekleniyor." CI yeşil olmadan testler geçti deme. Üretime hazır olmayan özellikleri belirt.

### Değerlendirme rubriği (100 puan)

| Alan | Puan |
|---|---:|
| C# / domain kuralları ve okunabilirlik | 15 |
| HTTP / validation / API sözleşmesi | 15 |
| SQL / EF / transaction / concurrency | 20 |
| Kimlik ve kaynak yetkisi | 15 |
| Unit ve integration testleri | 15 |
| Docker / CI / dokümantasyon | 10 |
| Mimari karar ve hata senaryosu | 10 |

**Mezuniyet kriteri:** Boş repo'dan API oluşturabiliyor, testlerle doğrulayabiliyor, bir SQL sorgusunu açıklayabiliyor, güvenli authentication/authorization tasarlayabiliyor ve deployment hatasını teşhis edebiliyorsan temel backend yeterliliğini göstermiş olursun. Profesyonel ustalık gerçek proje, kod review, hata teşhisi ve sürekli çalışma gerektirir. Bu kurs tüm yazılım alanlarını (frontend, mobil, gömülü sistemler vb.) kapsamaz.

---
Eğitimin sonu. · [İlerleme takibi](../PROGRESS.md)
