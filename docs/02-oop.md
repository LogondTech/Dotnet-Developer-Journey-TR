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
[Sonraki ders →](03-exception-handling.md) · [İlerleme takibi](../PROGRESS.md)
