# 05 — Dependency Injection (DI)

[🏠 Müfredat](../README.md) · [← Önceki ders](04-testing-debugging.md)

> Kodları okuyup geçme. Yeni bir .NET 10 console projesi aç, her bağımsız örneği ayrı ayrı Program.cs içine yazarak dene. Bir örnek önceki değişkenleri kullanıyorsa aynı dosyada devam et.

## 1. Bağımlılık nedir?

Sipariş sınıfı bildirim göndermek için başka bir nesneye ihtiyaç duyar. Her seferinde kendi EmailSender nesnesini new ile oluşturursa onu değiştirmek ve test etmek zorlaşır.

DI, gerekli nesneyi dışarıdan sağlamaktır. En çok constructor injection tercih edilir.

```csharp
var siparis = new SiparisService(new ConsoleBildirim());
siparis.Tamamla();

public interface IBildirim
{
    void Gonder(string mesaj);
}
public class ConsoleBildirim : IBildirim
{
    public void Gonder(string mesaj) => Console.WriteLine(mesaj);
}
public class SiparisService(IBildirim bildirim)
{
    public void Tamamla() => bildirim.Gonder("Sipariş tamamlandı");
}
```

SiparisService bildirim mekanizmasını bilmez. Testte sahte bir IBildirim verilebilir.

```mermaid
flowchart LR
 A[DI Container] --> B[SiparisService]
 A --> C[ConsoleBildirim]
 B --> D[IBildirim]
 C -. implements .-> D
```

## 2. ASP.NET Core DI Container

Web API Program.cs içinde:

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IBildirim, ConsoleBildirim>();
builder.Services.AddScoped<SiparisService>();
var app = builder.Build();
app.MapPost("/orders", (SiparisService service) =>
{
    service.Tamamla();
    return Results.Ok();
});
app.Run();
```

Yukarıdaki interface ve sınıfları ayrı dosyalara ekle. Container bağımlılık ağacını çözer.

| Lifetime | Ömür | Örnek |
|---|---|---|
| Transient | Her çözümlemede yeni | Durumsuz yardımcı |
| Scoped | Her HTTP isteğinde bir | DbContext |
| Singleton | Uygulama süresince bir | Thread-safe ortak servis |

Singleton içine scoped DbContext doğrudan enjekte etmek lifetime hatasına yol açar. Singleton'ın paylaşılan değişebilir durumu eşzamanlı isteklerde risklidir.

## 3. DI ve DIP farkı

DI nesneyi sağlama tekniğidir; Dependency Inversion ise yüksek seviyeli kodun somut ayrıntılar yerine soyutlamaya dayanması tasarım ilkesidir.

## 4. Alıştırmalar
- SMSBildirim ekleyip registration satırını değiştir.
- Guid Id property'li bir servis yaz; transient ve scoped ile aynı istek içindeki örnekleri karşılaştır.
- FakeBildirim ile gönderilen mesajı bir listede sakla, unit test yaz.

Kaynak: [Dependency injection in .NET](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection).


---

## Derinlemesine — DI olmadan neden zorlanırız?

```csharp
public class BadCheckout
{
    public void Complete() => new SmtpNotifier().Send("Sipariş tamamlandı");
}
public class SmtpNotifier
{
    public void Send(string message) => Console.WriteLine($"SMTP simülasyonu: {message}");
}
```

Checkout hem iş sürecini hem somut bildirim seçimini bilir. SMS'e geçince sınıf değişir; testte gerçek SMTP yerine fake kullanmak zordur. Constructor injection ile nesnenin ihtiyacı görünür hale gelir. Composition root (Program.cs) hangi implementation'ın kullanılacağını seçer.

### Container nasıl nesne kurar?

```mermaid
sequenceDiagram
 participant H as HTTP isteği
 participant DI as Request scope
 participant S as Checkout
 participant N as Notifier
 H->>DI: Checkout iste
 DI->>N: Notifier oluştur veya mevcut scoped örneği al
 DI->>S: Constructor parametresini ver
 S-->>H: İşlemi yap
 H->>DI: Scope sona erer
```

Container tip kayıtlarını bilir. Constructor parametrelerini çözerek bağımlılık ağacını kurar. Bağımlılık kaydı eksikse InvalidOperationException alabilirsin. A -> B -> A dairesel bağımlılığı çözemez; sorumlulukları yeniden tasarla.

### Lifetime'ı gözünle gör

Yeni web projesi Program.cs:
```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTransient<TransientId>();
builder.Services.AddScoped<ScopedId>();
builder.Services.AddSingleton<SingletonId>();
builder.Services.AddScoped<IdPair>();
var app = builder.Build();
app.MapGet("/ids", (TransientId t, ScopedId s, SingletonId single, IdPair pair) => new
{
    transient1 = t.Id, transient2 = pair.T.Id,
    scoped1 = s.Id, scoped2 = pair.S.Id,
    singleton = single.Id
});
app.Run();
class TransientId { public Guid Id { get; } = Guid.NewGuid(); }
class ScopedId { public Guid Id { get; } = Guid.NewGuid(); }
class SingletonId { public Guid Id { get; } = Guid.NewGuid(); }
record IdPair(TransientId T, ScopedId S);
```

/ids çağır: transient1 ve transient2 farklı; scoped1 ve scoped2 aynı olmalı. İkinci HTTP isteğinde scoped değişir, singleton aynı kalır. Singleton süreç bazındadır; 3 pod varsa 3 ayrı singleton vardır.

### Lifetime hatasını anla

```mermaid
flowchart TD
 A[Singleton - tüm süreç] --> B["Scoped DB context - tek istek"]
 B --> C["HATA: scoped ömrünün dışına taşar"]
```

Singleton içine DbContext enjekte etme. BackgroundService singleton olarak çalışır; her iş döngüsünde IServiceScopeFactory.CreateScope() veya CreateAsyncScope() ile scope aç, scoped servisi oradan çöz. Normal iş sınıflarında IServiceProvider ile her bağımlılığı elle çekmek (service locator) bağımlılıkları gizler; constructor injection tercih et.

### Options pattern ve konfigürasyon

appsettings.json:
```json
{ "Shop": { "Currency": "TRY", "FreeShippingLimit": 500 } }
```

Program.cs kayıtları:
```csharp
builder.Services.AddOptions<ShopOptions>()
    .Bind(builder.Configuration.GetSection("Shop"))
    .Validate(x => x.FreeShippingLimit >= 0, "Limit negatif olamaz")
    .ValidateOnStart();
```

```csharp
public class ShopOptions
{
    public string Currency { get; set; } = "TRY";
    public decimal FreeShippingLimit { get; set; }
}
public class ShippingService(Microsoft.Extensions.Options.IOptions<ShopOptions> options)
{
    public decimal Cost(decimal total) =>
        total >= options.Value.FreeShippingLimit ? 0 : 50m;
}
```

IOptions sabit okuma, IOptionsSnapshot scoped yeniden hesaplanan ayarlar, IOptionsMonitor değişiklikleri izleme senaryolarında kullanılabilir. Parola ve anahtarı appsettings dosyasında Git'e koyma; yerel user-secrets, ortam değişkeni, üretimde secret yönetimi kullan.

### Test edilebilir DI örneği

```csharp
public interface IClock { DateTimeOffset UtcNow { get; } }
public class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
public class FixedClock(DateTimeOffset now) : IClock
{
    public DateTimeOffset UtcNow => now;
}
public class Campaign(IClock clock)
{
    public bool Active(DateTimeOffset deadline) => clock.UtcNow < deadline;
}
```

FixedClock ile kampanyanın bitiş anında nasıl çalıştığını deterministik test edersin. Modern .NET'te TimeProvider da bu amaçla kullanılabilir. Her sınıf için interface şart değil; değişken dış bağımlılık ve test ihtiyacı varsa mantıklı.

### Sınav ve çözüm
- Singleton thread-safe olmak zorunda mı? Paylaşılan mutable durum kullanıyorsa eşzamanlı erişimi güvenli tasarla.
- Scoped her çağrıda yeni midir? Aynı scope içinde aynı örnek çözülür.
- Interface DI için zorunlu mu? Hayır, somut sınıf da enjekte edilebilir.
- Container oluşturduğu disposable nesneyi ne zaman kapatır? İlgili scope veya provider sona erdiğinde; dışarıdan verilen örneklerin sahipliği ayrıca değerlendirilir.

**Geçiş kriteri:** /ids laboratuvarını çalıştır, sonuçları yorumla, yanlış lifetime örneğini açıklayabil ve bildirim uygulamasını iş sınıfını değiştirmeden değiştir.

---
[Sonraki ders →](06-solid.md) · [İlerleme takibi](../PROGRESS.md)
