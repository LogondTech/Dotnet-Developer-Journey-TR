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
[Sonraki ders →](07-linq.md) · [İlerleme takibi](../PROGRESS.md)
