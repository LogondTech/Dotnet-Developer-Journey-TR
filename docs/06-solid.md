# 06 — SOLID: sürdürülebilir tasarım

[🏠 Müfredat](../README.md) · [← Önceki ders](05-dependency-injection.md)

> Kodları okuyup geçme. Yeni bir .NET 10 console projesi aç, her bağımsız örneği ayrı ayrı Program.cs içine yazarak dene. Bir örnek önceki değişkenleri kullanıyorsa aynı dosyada devam et.

## 1. SOLID nedir?

Beş tasarım ilkesidir; amaç değişiklik maliyetini ve bağımlılık karmaşasını azaltmaktır. Her sınıfa interface koymak SOLID değildir.

| Harf | İlke | Pratik anlam |
|---|---|---|
| S | Single Responsibility | Bir değişme nedeni |
| O | Open/Closed | Yeni davranış eklerken mevcut kuralları mümkün olduğunca değiştirme |
| L | Liskov Substitution | Alt tür sözleşmeyi bozmamalı |
| I | Interface Segregation | Gereksiz metotlara bağımlı kılma |
| D | Dependency Inversion | Soyutlamalara bağımlı ol |

## 2. SRP

Sipariş hesaplama, veritabanına kaydetme ve e-posta gönderme tek sınıfta birleşirse üç farklı değişiklik nedeni olur. Hesaplayıcı, repository ve bildirim sorumluluklarını ihtiyaca göre ayır.

## 3. OCP ve DIP örneği

```csharp
var sepet = new Sepet(new OgrenciIndirimi());
Console.WriteLine(sepet.Toplam(200m)); // 180

public interface IIndirim
{
    decimal Uygula(decimal tutar);
}
public class OgrenciIndirimi : IIndirim
{
    public decimal Uygula(decimal tutar) => tutar * 0.9m;
}
public class Indirimsiz : IIndirim
{
    public decimal Uygula(decimal tutar) => tutar;
}
public class Sepet(IIndirim indirim)
{
    public decimal Toplam(decimal tutar) => indirim.Uygula(tutar);
}
```

Yeni KampanyaIndirimi eklemek Sepet kodunu değiştirmeyi gerektirmez. Sepet somut indirim türünü bilmez.

```mermaid
classDiagram
 Sepet --> IIndirim
 IIndirim <|.. OgrenciIndirimi
 IIndirim <|.. Indirimsiz
```

## 4. LSP

Her IIndirim implementasyonu geçerli tutara sözleşmeyle uyumlu çıktı vermeli. Bir alt sınıf, taban sözleşmesinin kabul ettiği değerleri sebepsiz reddediyorsa yerine kullanılabilirlik bozulur. Sözleşmeyi testlerle tanımla.

## 5. ISP

Bir ICalisan interface'ine KodYaz, YemekPisir, AracSur metotlarının tümünü koymak yerine görev bazlı küçük interface'ler oluştur. İstemci yalnızca ihtiyacı olan metodu bilsin.

## 6. Alıştırmalar
- Sepet içine kampanyaya göre büyüyen if zinciri yaz, ardından strategy örneğiyle karşılaştır.
- IIndirim için tüm uygulamalarda sonuç 0 ile tutar arasında olmalı testi yaz.
- Gereksiz yere kullanılan interface'i kaldırmanın daha sade olduğu bir örnek düşün.

Kaynak: [ASP.NET Core mimari ilkeleri](https://learn.microsoft.com/dotnet/architecture/modern-web-apps-azure/architectural-principles).


---

## Derinlemesine — İlkeleri değişiklik senaryosuyla öğren

SOLID ilkeleri matematik kuralı değildir. Bir tasarımın ne kadar kolay değiştirilebildiğini düşünmek için araçtır. Gereksiz katmanlar, soyutlamalar ve interface'ler de maliyet yaratabilir. Aşağıdaki kötü örnek, birden fazla sorunun tek sınıfta nasıl toplandığını gösterir.

```csharp
public class BadOrder
{
    public decimal Complete(decimal price, int qty, string customerType)
    {
        decimal total = price * qty;
        if (customerType == "student") total *= 0.9m;
        File.AppendAllText("orders.txt", $"{total}\n");
        Console.WriteLine("E-posta gönderildi (simülasyon)");
        return total;
    }
}
```

İndirim değişirse, kayıt ortamı SQL olursa, bildirim SMS olursa aynı sınıf değişir. Test çalıştırınca diske yazabilir. Bu kod küçük prototip için anlaşılabilir ama gereksinimler büyüdüğünde ayrım faydalıdır.

### SRP ve OCP ile refactor

```csharp
public interface IDiscount
{
    decimal Apply(decimal subtotal);
}
public class StudentDiscount : IDiscount
{
    public decimal Apply(decimal subtotal) => subtotal * 0.9m;
}
public class NoDiscount : IDiscount
{
    public decimal Apply(decimal subtotal) => subtotal;
}
public class PriceCalculator(IDiscount discount)
{
    public decimal Calculate(decimal price, int quantity)
    {
        if (price < 0 || quantity < 1) throw new ArgumentOutOfRangeException();
        return discount.Apply(price * quantity);
    }
}
```

PriceCalculator fiyat hesaplamaya odaklıdır. Yeni indirim türü yeni bir implementation olabilir; selection policy yine bir yerde değişebilir (OCP her değişikliği sıfırlamak demek değildir). Interface'in sözleşmesi negatif olmayan bir tutardan 0 ile tutar arasında sonuç üretmek olarak tanımlanırsa uygulamalar bunu korumalı.

### LSP — Sözleşme gerçekten ne demek?

```csharp
public interface IReadableStorage
{
    string? Get(string key);
}
public interface IWritableStorage : IReadableStorage
{
    void Put(string key, string value);
}
public class MemoryStorage : IWritableStorage
{
    private readonly Dictionary<string, string> data = [];
    public string? Get(string key) => data.GetValueOrDefault(key);
    public void Put(string key, string value) => data[key] = value;
}
```

Salt okunur bir kaynak IWritableStorage uygulayıp Put'ta NotSupportedException fırlatırsa istemci sözleşmesinin beklentisini bozar. Yalnız IReadableStorage uygulaması daha doğru olabilir. LSP, sadece derlenebilir tip uyumu değil davranışsal uyumdur. Preconditions'u keyfî güçlendirme, postconditions'u zayıflatma ve invariant'ları bozma.

### ISP — Her tüketici yalnız ihtiyacını bilsin

Bir raporlama servisi yalnız Get kullanıyorsa IReadableStorage'a bağlanır. Yazma yetkisi ve Put davranışı gereksizdir. Küçük interface'ler test ve güvenlik sınırlarını da sadeleştirebilir; ancak her tek metodu otomatik ayrı interface yapma.

### DIP — İş kuralları dış ayrıntılara bağlanmasın

```csharp
public interface IOrderStore { void Save(decimal total); }
public interface IOrderNotification { void Send(decimal total); }
public class OrderWorkflow(PriceCalculator calculator, IOrderStore store,
    IOrderNotification notification)
{
    public decimal Complete(decimal price, int quantity)
    {
        decimal total = calculator.Calculate(price, quantity);
        store.Save(total);
        notification.Send(total);
        return total;
    }
}
```

Domain ve application katmanları kendi ihtiyaçları için sözleşme tanımlar. Infrastructure SQL, dosya veya e-posta adaptörlerini sağlar. Bu demo kaydetme ve bildirim arasında tutarlılık garantisi vermez; production sisteminde outbox gibi bir çözüm düşün. DI sadece implementation'ları dışarıdan sağlar; DIP bağımlılığın yönünü belirler.

```mermaid
flowchart LR
 W[OrderWorkflow] --> P[PriceCalculator]
 W --> S[IOrderStore]
 W --> N[IOrderNotification]
 DB[SQL adaptörü] -. implements .-> S
 E[Email adaptörü] -. implements .-> N
```

### Clean code ilkeleri

KISS: en basit yeterli çözümü seç. YAGNI: gerçek ihtiyaç yoksa ileride belki gerekir diye karmaşıklık ekleme. DRY: aynı bilginin birden fazla yerde bağımsız sürdürülmesini önle; tesadüfen benzer iki kodu zorla birleştirme. İsimler iş amacını ifade etsin; çok büyük metotları sorumluluğa göre böl. Refactor davranışı değiştirmeden iç tasarımı iyileştirir; önce testlerle davranışı sabitle.

### Uygulama görevi ve çözüm kontrolü

Kötü örneğe premium müşteri indirimi, SMS ve SQL kayıt ekle. Önce eski kodda kaç değişiklik yaptığını say. Sonra yukarıdaki tasarımda yeni PremiumDiscount, SqlOrderStore ve SmsNotification implementation'larını ekle. PriceCalculator ve OrderWorkflow değişmemeli; DI kayıtları değişebilir. Her sınıf için neden var sorusunu tek cümleyle cevapla.

### Mülakat soruları
1. SOLID kullanmak her sınıfa interface yazmak mı? Hayır.
2. SRP bir sınıfın tek metodu olmalı demek mi? Hayır, tutarlı sorumluluk/değişiklik nedeni.
3. DIP ve DI aynı mı? Hayır, biri ilke diğeri teknik.
4. LSP ihlalini testle nasıl bulursun? Aynı sözleşme testlerini tüm implementasyonlara uygula.
5. OCP ne zaman gereksiz? Davranış değişmeyecek kadar basitken önceden aşırı soyutlama maliyetlidir.

**Geçiş kriteri:** Kötü kodu test yazıp refactor et; her ilke için kendi projen üzerinden bir önce/sonra örneği göster.

---
[Sonraki ders →](07-linq.md) · [İlerleme takibi](../PROGRESS.md)
