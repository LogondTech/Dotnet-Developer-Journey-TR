# 02 — OOP: nesne yönelimli programlama

[🏠 Müfredat](../README.md) · [← Önceki ders](01-csharp-temelleri.md)

> Kodları okuyup geçme. Yeni bir .NET 10 console projesi aç, her bağımsız örneği ayrı ayrı Program.cs içine yazarak dene. Bir örnek önceki değişkenleri kullanıyorsa aynı dosyada devam et.

## 1. Sınıf ve nesne

Class bir şablondur; object bu şablondan üretilmiş örnektir. Kitap sınıfı genel özellikleri tanımlar, raftaki her kitap ayrı nesnedir.

```csharp
var kitap = new Kitap("C# Öğreniyorum", 150m);
Console.WriteLine(kitap.Baslik);
kitap.FiyatDegistir(180m);

public class Kitap
{
    public string Baslik { get; }
    public decimal Fiyat { get; private set; }

    public Kitap(string baslik, decimal fiyat)
    {
        if (string.IsNullOrWhiteSpace(baslik))
            throw new ArgumentException("Başlık boş olamaz");
        Baslik = baslik;
        FiyatDegistir(fiyat);
    }

    public void FiyatDegistir(decimal fiyat)
    {
        if (fiyat < 0) throw new ArgumentOutOfRangeException(nameof(fiyat));
        Fiyat = fiyat;
    }
}
```

Constructor nesne yaratılırken çalışır. Property veriyi sunar. private set dışarıdan kontrolsüz değişimi önler.

## 2. Dört temel ilke

**Encapsulation (kapsülleme):** veriyi ve kurallarını birlikte saklamak. Kitap fiyatı yalnızca doğrulama yapan metotla değişir.

**Abstraction (soyutlama):** ayrıntıyı saklayıp gereken sözleşmeyi açmak. Ödeme metodu kullanıcıya kart ağı ayrıntılarını göstermek zorunda değildir.

**Inheritance (kalıtım):** is-a ilişkisi, ortak davranışın taban sınıftan alınması. Her e-kitap bir üründür ancak her ürün e-kitap değildir.

**Polymorphism (çok biçimlilik):** aynı sözleşmenin farklı uygulamaları.

```csharp
IOdeme[] yontemler = [new KartOdeme(), new HavaleOdeme()];
foreach (IOdeme yontem in yontemler)
    yontem.Ode(100m);

public interface IOdeme
{
    void Ode(decimal tutar);
}
public class KartOdeme : IOdeme
{
    public void Ode(decimal tutar) => Console.WriteLine($"Kart: {tutar}");
}
public class HavaleOdeme : IOdeme
{
    public void Ode(decimal tutar) => Console.WriteLine($"Havale: {tutar}");
}
```

Bu yalnızca simülasyon; gerçek para transferi yapılmaz.

```mermaid
classDiagram
 class IOdeme {
   <<interface>>
   +Ode(decimal tutar)
 }
 IOdeme <|.. KartOdeme
 IOdeme <|.. HavaleOdeme
```

## 3. Abstract class mı interface mi?

Abstract class ortak durum ve kod taşıyabilir; interface bağımlılıkların sözleşmesini tarif eder. C# bir sınıfın tek taban sınıfı fakat birden fazla interface'i olabilir. Gereksiz kalıtım yerine composition (has-a, örneğin sepetin ürünleri olması) kullan.

## 4. Value ve reference type

int gibi value type değer kopyalar. Class değişkeni nesneye referans tutar. `var b = a;` iki sınıf değişkenini aynı nesneye işaret ettirebilir; otomatik derin kopya oluşturmaz. String değiştirilemez bir reference type'tır.

## 5. Alıştırmalar
- Kitap sınıfına Stok ve Sat(int adet) ekle. Negatif stok oluşmasını engelle.
- IOdeme'ye KapidaOdeme sınıfı ekle, eski sınıfları değiştirmeden çalıştır.
- Sepet sınıfı içine List<Kitap> ekle; dışarıya yalnızca IReadOnlyList sunmayı dene.

**Kontrol:** Interface nesne midir? Hayır, bir sözleşmedir; değişken gerçek uygulamaya referans verir.

Kaynak: [OOP — Microsoft Learn](https://learn.microsoft.com/dotnet/csharp/fundamentals/tutorials/oop).


---

## Derinlemesine 1 — Nesne tasarımının amacı

OOP, kodu yalnız sınıflara bölmek değildir. Bir nesnenin hangi durumu taşıdığı, hangi davranışlara izin verdiği ve hangi kuralları koruduğu önemlidir. Örneğin banka hesabının bakiyesi negatif olmamalıysa dışarıdan public set açmak yerine ParaCek metodunda kontrol edersin. Böylece invariant (her geçerli durumda doğru olması gereken kural) korunur.

```csharp
var order = new Order(42);
order.Add("C#", 100m, 2);
Console.WriteLine(order.Total); // 200
order.Submit();
// order.Add("SQL", 50m, 1); // exception

public class Order(int id)
{
    private readonly List<OrderLine> lines = [];
    public int Id { get; } = id;
    public bool IsSubmitted { get; private set; }
    public IReadOnlyList<OrderLine> Lines => lines.AsReadOnly();
    public decimal Total => lines.Sum(x => x.Price * x.Quantity);

    public void Add(string title, decimal price, int quantity)
    {
        if (IsSubmitted) throw new InvalidOperationException("Sipariş gönderilmiş.");
        if (string.IsNullOrWhiteSpace(title) || price <= 0 || quantity <= 0)
            throw new ArgumentException("Geçersiz ürün.");
        lines.Add(new OrderLine(title, price, quantity));
    }
    public void Submit()
    {
        if (IsSubmitted || lines.Count == 0) throw new InvalidOperationException();
        IsSubmitted = true;
    }
}
public record OrderLine(string Title, decimal Price, int Quantity);
```

Order.Id kimliği, lines özel iç durum, Total hesaplanan property, Add ve Submit iş davranışıdır. ReadOnlyList dışarıdan listeyi değiştirmeyi engelleyen yüzey sunar; burada AsReadOnly ile doğrudan List'e cast edilmesi de engellenir. OrderLine immutable record olarak küçük değer benzeri bir veri taşır. Gerçek domain'de fiyatı ve ürün adını istemciden körü körüne alma; güvenilir katalogdan al.

## Derinlemesine 2 — Constructor, erişim belirleyiciler, static

| Anahtar | Anlam |
|---|---|
| public | Her erişilebilir koddan |
| private | Sınıfın kendi içinden |
| protected | Sınıf ve türevleri |
| internal | Aynı assembly içinden |
| readonly | Alanın ataması constructor/initializer ile sınırlı (referansın içi değişebilir) |
| static | Nesneye değil tipe ait |

Constructor geçerli nesne üretmek için gerekli veriyi alır. Overload aynı isimli farklı parametre imzalarıdır; override kalıtımdaki virtual davranışı değiştirir. Bunları karıştırma.

```csharp
Notification n = new EmailNotification();
n.Send("Merhaba"); // Email
abstract class Notification
{
    public void Send(string message)
    {
        if (string.IsNullOrWhiteSpace(message)) throw new ArgumentException();
        Deliver(message);
    }
    protected abstract void Deliver(string message);
}
class EmailNotification : Notification
{
    protected override void Deliver(string message) =>
        Console.WriteLine($"Email: {message}");
}
```

Abstract method türevde uygulama ister, virtual varsayılan gövde sunabilir. sealed türetmeyi veya override'ı engeller. Yukarıdaki Send ortak doğrulama, Deliver değişken davranıştır. Gerçekten ortak bir invariant yoksa composition ile ayrı nesneleri birleştirmek daha esnek olabilir.

## Derinlemesine 3 — Tipler, eşitlik, record ve generics

```csharp
var a = new Product("Kitap");
var b = a;
b.Title = "Yeni";
Console.WriteLine(a.Title); // Yeni
var x = new Money(10m, "TRY");
var y = new Money(10m, "TRY");
Console.WriteLine(x == y); // True
class Product(string title)
{
    public string Title { get; set; } = title;
}
record Money(decimal Amount, string Currency);
```

Class varsayılan olarak referans eşitliği kullanır (override edilebilir). Record varsayılan olarak bileşen değerlerini karşılaştırır; içte List gibi mutable nesne varsa derin kopya veya derin eşitlik kendiliğinden oluşmaz. struct değer tipidir; büyük mutable struct'lardan kaçın, kopyalama maliyetini ve davranışı düşün.

Entity kimliğiyle, value object değeriyle ayırt edilir. Sipariş ID 42 değişen özelliklere rağmen aynı sipariştir. Para 10 TRY değeri başka 10 TRY ile eşit kabul edilebilir. Generic bir Repository<T> yazmak mümkün olsa da her domain için aynı CRUD soyutlaması gerekmeyebilir.

## Derinlemesine 4 — Composition ve tasarım kalıplarına giriş

Strategy değişebilir algoritmayı interface arkasında sunar. Factory yaratma kararını merkezileştirir. Adapter dış sistemin arayüzünü kendi sözleşmene uyarlar. Decorator var olan davranışın etrafına log, ölçüm veya cache ekler. Bunları isim ezberlemek için değil, gerçek değişiklik ihtiyacını çözmek için kullan.

```mermaid
classDiagram
 class OrderService
 class IPriceRule {
   <<interface>>
   +Calculate(decimal amount) decimal
 }
 OrderService --> IPriceRule
 IPriceRule <|.. RegularRule
 IPriceRule <|.. StudentRule
```

### Çözümlü egzersiz — Stok

```csharp
public class Stock
{
    public int Available { get; private set; }
    public Stock(int initial)
    {
        if (initial < 0) throw new ArgumentOutOfRangeException(nameof(initial));
        Available = initial;
    }
    public bool TryReserve(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (quantity > Available) return false;
        Available -= quantity;
        return true;
    }
}
```

Beklenen stok yetersizliğinde false, geçersiz parametrede exception. Stock(5), TryReserve(2) -> true ve Available 3; TryReserve(4) -> false ve Available 3. Bu nesne çok thread'li ve veritabanı eşzamanlılığı için tek başına güvenli değildir; ileri derslerde transaction ile çözeceğiz.

### Kendini sınav et
- Neden public set her yerde kullanmamalıyız? İş kuralını atlamaya izin verir.
- Interface ile abstract class farkı? Sözleşme ve ortak uygulama/durum ihtiyaçları farklıdır.
- Inheritance ne zaman yanlış? Alt tür gerçekte taban türün sözleşmesine uymuyor veya yalnız kod tekrarını önlemek için yapılıyorsa.
- Bir class referansını başka değişkene atarsam derin kopya olur mu? Hayır.
- Neden composition? Davranışları bağımsız değiştirmeyi kolaylaştırabilir.

**Geçiş kriteri:** Katalog, sepet ve stok sınıflarını kurallarını koruyacak şekilde modelle; en az bir interface ile değişebilir davranış tasarla ve nedenini açıkla.

---
[Sonraki ders →](03-exception-handling.md) · [İlerleme takibi](../PROGRESS.md)
