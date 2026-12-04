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
Eğitimin sonu. · [İlerleme takibi](../PROGRESS.md)
