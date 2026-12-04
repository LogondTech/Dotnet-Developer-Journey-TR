# 04 — Testing ve Debugging

[🏠 Müfredat](../README.md) · [← Önceki ders](03-exception-handling.md)

> Kodları okuyup geçme. Yeni bir .NET 10 console projesi aç, her bağımsız örneği ayrı ayrı Program.cs içine yazarak dene. Bir örnek önceki değişkenleri kullanıyorsa aynı dosyada devam et.

## 1. Test neden var?

Her değişiklikten sonra sepet hesabını elle denemek yerine beklenen davranışı kodla doğrularız. Debugging ise hata oluştuğunda nedenini bulma sürecidir.

| Tür | Neyi doğrular? |
|---|---|
| Unit | Tek fonksiyon veya sınıfın davranışı |
| Integration | Birlikte çalışan gerçek bileşenler |
| End-to-end | Kullanıcıdan sisteme tam akış |

```mermaid
flowchart TD
 A[Az sayıda uçtan uca test] --> B[Entegrasyon testleri]
 B --> C[Çok sayıda hızlı unit test]
```

## 2. xUnit ile ilk test

```bash
dotnet new xunit -n Sepet.Tests -f net10.0
cd Sepet.Tests
dotnet test
```

UnitTest1.cs içeriğini değiştir:

```csharp
using Xunit;

public class SepetTests
{
    [Theory]
    [InlineData(100, 2, 200)]
    [InlineData(100, 3, 270)]
    [InlineData(250, 1, 225)]
    public void Hesapla_BeklenenSonucuVerir(int fiyat, int adet, int beklenen)
    {
        // Arrange: parametreler hazır
        // Act
        decimal sonuc = Hesapla(fiyat, adet);
        // Assert
        Assert.Equal((decimal)beklenen, sonuc);
    }

    static decimal Hesapla(decimal fiyat, int adet)
    {
        decimal toplam = fiyat * adet;
        return toplam >= 250m ? toplam * 0.9m : toplam;
    }
}
```

Fact tek senaryoyu, Theory veri setleriyle birden fazla senaryoyu test eder. Gerçek projede Hesapla metodu ayrı domain projesinde bulunur; test onu çağırır.

## 3. Debugger kullanımı

IDE'de bir satıra breakpoint koy. F5 ile debug başlat; Variables/Locals penceresinde değerleri incele. Step Over satırı çalıştırır, Step Into metodun içine girer, Step Out çağıran metoda döner. Watch ile toplam değişkenini izle.

## 4. Test kalitesi

Sadece mutlu senaryoyu değil sınırları da test et: 249.99, 250 ve 250.01. Testler bağımsız olsun. Saat veya rastgele değer bağımlılığını kontrol et. Mock harici bağımlılığı taklit eder; her nesneyi mock'lamak gereksizdir.

## 5. Alıştırmalar
- İndirim eşiğini yanlışlıkla > yap, hangi testin bozulduğunu gör.
- Negatif adet için Assert.Throws ekle; metodu önce doğrulama yapacak şekilde güncelle.
- Breakpoint ile indirimin hangi satırda uygulandığını izle.

Kaynak: [Unit testing .NET](https://learn.microsoft.com/dotnet/core/testing/).


---

## Derinlemesine — Testi bir sözleşme olarak düşün

Testin adı davranışı açıklamalı: CalculateTotal_WhenTotalIs250_AppliesDiscount. Metodun nasıl yazıldığından çok ne sonuç verdiğini doğrula. AAA (Arrange, Act, Assert) testin kurulumunu, çalıştırılmasını ve doğrulamasını ayırır. Bir test yalnızca kendi hazırladığı veriye güvenmeli.

### Sınır değerleri tablosu

| Girdi | Beklenen | Neden |
|---|---:|---|
| 0 | 0 | Boş sepet |
| 249.99 | 249.99 | Eşiğin altı |
| 250 | 225 | Tam eşik |
| 250.01 | 225.01 (2 basamağa yuvarlandı) | Eşiğin üstü |
| -1 | Exception | Geçersiz değer |

### Test edilen gerçek sınıf

```csharp
public static class Pricing
{
    public static decimal Calculate(decimal total)
    {
        if (total < 0) throw new ArgumentOutOfRangeException(nameof(total));
        return Math.Round(total >= 250m ? total * 0.9m : total, 2,
            MidpointRounding.AwayFromZero);
    }
}
```

xUnit test dosyası:
```csharp
using Xunit;
public class PricingTests
{
    [Fact]
    public void AtThreshold_Discounts()
    {
        Assert.Equal(225m, Pricing.Calculate(250m));
    }
    [Fact]
    public void BelowThreshold_NoDiscount()
    {
        Assert.Equal(249.99m, Pricing.Calculate(249.99m));
    }
    [Fact]
    public void Negative_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Pricing.Calculate(-1m));
    }
}
```

Test ve üretim sınıfını ayrı projede tut. Test projesine `dotnet add reference ../Pricing/Pricing.csproj` gibi proje referansı ver. `dotnet test --filter FullyQualifiedName~PricingTests` belirli testleri seçer. Coverage ne kadar kodun çalıştırıldığını gösterir, assertion kalitesini kanıtlamaz.

### Test double'lar

Stub önceden belirlenmiş cevap döndürür. Fake basit çalışan alternatif (bellek içi repository) sunar. Mock çağrıları doğrulamaya odaklanabilir. Spy hangi çağrıların gerçekleştiğini kaydeder. Bunların isimlerinden çok testin amacını anlamak önemlidir.

```csharp
public interface INotifier { void Send(string message); }
public class Checkout(INotifier notifier)
{
    public void Complete(int id) => notifier.Send($"Order:{id}");
}
public class RecordingNotifier : INotifier
{
    public List<string> Messages { get; } = [];
    public void Send(string message) => Messages.Add(message);
}
```
Test:
```csharp
[Fact]
public void Complete_SendsNotification()
{
    var fake = new RecordingNotifier();
    new Checkout(fake).Complete(42);
    Assert.Equal("Order:42", Assert.Single(fake.Messages));
}
```
Gerçek e-posta göndermiyoruz. Sadece Checkout davranışını test ediyoruz. Harici sağlayıcıyla entegrasyonu ayrıca test et.

### ASP.NET Core entegrasyon testi

API projesinin Program.cs sonunda `public partial class Program { }` ekle; test projesine API referansı ve Microsoft.AspNetCore.Mvc.Testing 10.0.x paketi ekle. API'de GET /health endpoint'i olduğundan emin ol.

```csharp
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
public class HealthTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient client;
    public HealthTests(WebApplicationFactory<Program> factory)
        => client = factory.CreateClient();

    [Fact]
    public async Task Health_ReturnsSuccess()
    {
        var response = await client.GetAsync("/health");
        Assert.True(response.IsSuccessStatusCode);
    }
}
```

WebApplicationFactory test host kurar; routing, DI ve HTTP yanıtı birlikte doğrulanır. Veritabanı testinde production DB kullanma. SQLite in-memory veya test container seçeneklerinin davranış farkları vardır; gerçek sağlayıcıya özgü SQL için gerçek test DB daha güvenilirdir.

### Debugging sistematiği

1. Hatayı tekrar üret: hangi girdi, hangi ortam, hangi sürüm?
2. Beklenen ve gerçekleşen sonucu yaz.
3. Breakpoint koy; parametre, call stack ve değişkenleri incele.
4. Bir varsayım seç ve küçük deneyle test et.
5. Düzeltmeyi yap; hatayı tekrar yakalayacak regression test ekle.
6. Diğer testleri çalıştır.

Örneğin indirim beklenenden düşükse önce toplamın 250 olduğuna, sonra koşulun >= olduğuna, sonra yuvarlama sırasına bak. Rastgele satır değiştirmek hata nedenini gizleyebilir.

### CI nedir?

CI (continuous integration) her push/pull request sonrası restore, build ve test çalıştırarak hatayı erken görünür yapar. Yeşil CI tüm sistemin kusursuz olduğunu değil, tanımlı kontrollerin geçtiğini gösterir. Flaky test (aynı kodda bazen geçen bazen kalan) saat, ağ veya ortak state gibi bağımlılıklar yüzünden oluşabilir; yeniden çalıştırıp geçmesini beklemek çözüm değildir.

### Sınav
- Unit ve integration test farkını kendi örneğinle açıkla.
- Mock kullanırken gerçek DB sorgu hatasını yakalayabilir misin? Genellikle hayır.
- %100 coverage sıfır hata demek mi? Hayır.
- Testte DateTime.Now bağımlılığını nasıl kontrol edersin? TimeProvider gibi enjekte edilen saat kullan.
- Sonuçta doğru değer var ama iç metot farklı çalışıyor; test kırılmalı mı? Davranış sözleşmesi değişmediyse genellikle hayır.

Kaynak: [ASP.NET Core entegrasyon testleri](https://learn.microsoft.com/aspnet/core/test/integration-tests?view=aspnetcore-10.0).

**Geçiş kriteri:** Sepet, stok ve indirim için en az 10 bağımsız test yaz; bilinçli hata ekleyip testin yakaladığını göster.

---
[Sonraki ders →](05-dependency-injection.md) · [İlerleme takibi](../PROGRESS.md)
