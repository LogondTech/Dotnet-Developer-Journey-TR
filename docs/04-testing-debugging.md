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
[Sonraki ders →](05-dependency-injection.md) · [İlerleme takibi](../PROGRESS.md)
