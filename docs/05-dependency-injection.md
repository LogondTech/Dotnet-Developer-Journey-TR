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
[Sonraki ders →](06-solid.md) · [İlerleme takibi](../PROGRESS.md)
