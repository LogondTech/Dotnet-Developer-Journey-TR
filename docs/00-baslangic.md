# 00 — Sıfırdan başlangıç: .NET, SDK ve Git

[🏠 Müfredat](../README.md) · Başlangıç

> Kodları okuyup geçme. Yeni bir .NET 10 console projesi aç, her bağımsız örneği ayrı ayrı Program.cs içine yazarak dene. Bir örnek önceki değişkenleri kullanıyorsa aynı dosyada devam et.

## 1. Programlama nedir?

Bilgisayara adım adım talimat vermektir. Bir kitapçıda kasiyer önce ürünün fiyatını okur, adetle çarpar ve toplamı gösterir. Yazılımda aynı işi kodla tarif ederiz.

**C#** yazdığımız dil; **.NET** bu kodu derlemek ve çalıştırmak için kullandığımız platform; **ASP.NET Core** ise .NET üzerinde web uygulaması ve API geliştirmek için kullanılan framework'tür. .NET Core 3.1 eski bir sürümdür; bu eğitim modern .NET 10'u hedefler.

| Terim | Anlamı |
|---|---|
| SDK | Kod yazmak, derlemek, test etmek için araçlar |
| Runtime | Derlenmiş uygulamayı çalıştırır |
| CLR | Bellek, istisna ve kod çalıştırma yönetimi |
| NuGet | Hazır kütüphaneleri yönetir |
| IDE | Kod yazdığımız geliştirme ortamı |

```mermaid
flowchart LR
 A["C# kaynak kodu"] --> B["Derleyici"]
 B --> C["IL ve assembly"]
 C --> D[".NET Runtime / JIT"]
 D --> E["Çalışan program"]
```

## 2. Kurulum ve ilk uygulama

[.NET SDK](https://dotnet.microsoft.com/download) sayfasından .NET 10 SDK'yı kur. VS Code + C# Dev Kit veya Visual Studio kullanabilirsin. Terminalde:

```bash
dotnet --info
dotnet --list-sdks
dotnet new console -n IlkUygulamam -f net10.0
cd IlkUygulamam
dotnet run
```

Program.cs dosyasını aşağıdakiyle değiştir:

```csharp
Console.Write("Adın nedir? ");
string? ad = Console.ReadLine();
Console.WriteLine($"Merhaba, {ad ?? "ziyaretçi"}!");
```

`Console.Write` aynı satırda yazar, `ReadLine` klavyeden satır okur, `WriteLine` yeni satıra geçer. `string?` değer bulunmayabileceğini belirtir. `??` sol taraf null ise sağ tarafı kullanır.

## 3. Proje yapısı

`Program.cs` kaynak kodudur. `.csproj` hedef framework ve bağımlılıkları tanımlar. `bin/` derleme çıktısı, `obj/` geçici derleme verisidir; bunları Git'e koyma.

```bash
dotnet restore
dotnet build
dotnet run
dotnet test
```

Restore paketleri indirir, build derler, run çalıştırır, test otomatik testleri çalıştırır (test projesi varsa).

## 4. Git ve GitHub

Git bilgisayarında değişiklik geçmişini yönetir; GitHub depoyu uzakta saklar. Commit bir değişiklik kaydı, branch paralel çalışma dalıdır.

```bash
git clone https://github.com/LogondTech/Dotnet-Developer-Journey-TR.git
cd Dotnet-Developer-Journey-TR
git status
git switch -c alistirma/ilk-program
# Dosyaları düzenledikten sonra:
git add .
git commit -m "İlk alıştırmam"
```

## 5. Alıştırmalar
- Kullanıcıdan şehir ve isim al, tek satırda yazdır.
- Program.cs içine yazım hatası ekle, build çıktısını incele ve düzelt.
- Git status ile hangi dosyaların değiştiğini bul.

**Kontrol sorusu:** SDK ve runtime arasındaki fark nedir? SDK geliştirme araçlarını da içerir; runtime çalıştırma ortamıdır.

Kaynak: [Microsoft Learn — .NET](https://learn.microsoft.com/dotnet/core/introduction).


---

## Derinlemesine 1 — Bir yazılım geliştiricisi gerçekte ne yapar?

Bir kitapçı sahibi senden "müşteriler internetten kitap alabilsin" dediğinde hemen kod yazma. Önce problemi küçük gereksinimlere böl: kitap listeleme, stok kontrolü, sepet, ödeme, sipariş takibi. Her gereksinim için girdi, işlem, çıktı ve hata durumlarını yaz. Örneğin stok kontrolünün girdisi kitap kimliği ve adet, işlemi stokla karşılaştırma, çıktısı satışın mümkün olup olmadığıdır. Adet sıfırsa veya kitap bulunamadıysa ne olacağını da belirle. Algoritma, çözümün dil bağımsız adımlarıdır; kod bu adımların bilgisayara aktarılmasıdır.

### Bilgisayarın içindeki parçalar

| Parça | Rolü | Kitapçı örneği |
|---|---|---|
| CPU | Talimatları işler | Kasiyerin hesap yapması |
| RAM | Çalışma sırasında veriyi tutar | Tezgâh üzerindeki sepet |
| Disk | Kalıcı veri saklar | Depodaki kayıt defteri |
| Ağ | Bilgisayarlar arasında iletişim | Telefon hattı |
| İşletim sistemi | Süreç, dosya, bellek ve cihazları yönetir | Mağaza yönetimi |

Bir uygulama çalıştırıldığında işletim sistemi bir **process** oluşturur. Bir süreç içinde birden çok thread olabilir. Sürecin sonlanması RAM'deki sepeti yok eder, fakat diske kaydedilen sipariş kalabilir. Veritabanı bu kalıcılığı ve eşzamanlı erişimi yönetir.

### .NET ailesini doğru öğren

.NET Framework tarihsel olarak Windows odaklı platformdur. .NET Core çapraz platformlu yeni neslin eski adıdır. .NET 5 ve sonrası modern birleşik platformdur; ASP.NET Core bu platformun web framework'üdür. C# dışında F# gibi diller de .NET hedefleyebilir.

Derleyici, C# kaynak kodunu IL ve metadata içeren assembly'ye dönüştürür. CLR, JIT ile gerektiğinde makine kodu üretir. Garbage collector erişilemeyen managed nesnelerin belleğini geri kazanabilir; dosya ve bağlantı gibi dış kaynaklar için Dispose hâlâ önemlidir. Native AOT alternatif bir yayınlama modelidir; her kütüphane senaryosu için uygun olmayabilir.

### Terminali öğrenmeden ilerleme

Terminalde bulunduğun klasör, komutların hangi dosyalarda çalışacağını belirler. Windows PowerShell'de `Get-Location`, Linux/macOS'ta `pwd` ile konumunu gör. `cd ..` üst klasöre çıkar. `ls` (PowerShell'de de takma ad olarak çalışır) dosyaları listeler. Komut çalışmadığında önce doğru klasörde misin, sonra SDK kurulu mu, sonra hata metni ne diyor kontrol et.

```bash
mkdir DotnetLab
cd DotnetLab
dotnet new console -n HelloDotnet --framework net10.0
cd HelloDotnet
dotnet build
dotnet run
dotnet publish -c Release -o publish
```

Build ve publish aynı şey değildir: build geliştirme için derleme çıktısı üretir; publish dağıtım için gerekli dosyaları toplar. Framework-dependent yayın hedef makinede uyumlu runtime ister. Self-contained yayın runtime'ı da içerir ve hedef işletim sistemi/mimariye göre hazırlanır.

### .csproj dosyasını oku

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>
```

SDK derleme kurallarını getirir. OutputType Exe, çalıştırılabilir proje demektir. TargetFramework hangi API yüzeyini hedeflediğini belirler. ImplicitUsings ortak namespace'leri otomatik ekler. Nullable, null risklerini derleme zamanında analiz eder; tek başına runtime güvenliği sağlamaz.

NuGet paketi bir bağımlılıktır. Projeye paket eklediğinde csproj değişir, restore geçişli bağımlılıkları da çözer. Kaynağı güvenilir paketleri seç; lisansını, sürümünü ve güvenlik duyurularını kontrol et. Bir solution birden fazla projeyi organize eder; proje referansı başka bir projedeki derlenmiş tipleri kullanmayı sağlar.

### Git laboratuvarı: değişiklikleri yönet

```bash
git init -b main
git add .
git commit -m "İlk uygulama"
git switch -c feature/greeting
# Program.cs dosyasını değiştir
git diff
git add Program.cs
git commit -m "Kullanıcı selamlaması"
git switch main
git merge feature/greeting
git log --oneline --graph --all
```

Commit yerel değişiklik kaydıdır; push uzak depoya gönderir. Pull uzak değişiklikleri getirip birleştirir. Conflict iki dal aynı bölgeyi uyumsuz değiştirdiğinde ortaya çıkabilir. Çatışma işaretlerini düzenle, test et, sonra commit et. Gizli anahtarları .gitignore'a yazmak geçmişte commit edilmiş anahtarları silmez; sızıntı olursa anahtarı iptal edip yenile.

## Çözümlü uygulama: yaş hesaplayan ilk program

```csharp
Console.Write("Doğum yılın: ");
string? input = Console.ReadLine();
if (int.TryParse(input, out int year) &&
    year >= 1900 && year <= DateTime.Now.Year)
{
    int approximateAge = DateTime.Now.Year - year;
    Console.WriteLine($"Bu yıl yaklaşık {approximateAge} yaşındasın.");
}
else
{
    Console.WriteLine("Geçerli bir yıl gir.");
}
```

ReadLine metin döndürür; TryParse bunu sayıya çevirmeyi dener. && sağ tarafı yalnızca sol taraf doğruysa değerlendirir. Çıktı yaklaşık yaştır, doğum günü hesaba katılmaz. Tam yaş için doğum tarihini kullanmak gerekir.

### Sorun giderme rehberi

| Hata | Muhtemel neden | Ne yapmalı? |
|---|---|---|
| dotnet not found | SDK yok / PATH yanlış | SDK kur, terminali yeniden aç |
| MSB1003 | Yanlış klasör | csproj olan klasöre geç |
| NETSDK1045 | SDK hedef sürümü desteklemiyor | dotnet --list-sdks ve TargetFramework kontrolü |
| CS1002 | Noktalı virgül eksik | Derleyicinin verdiği satırı kontrol et |
| NU1301 | Paket kaynağı erişilemiyor | Ağ, proxy, NuGet kaynağını incele |

### Kendini sınav et
1. SDK ile runtime farkı nedir? **Cevap:** SDK geliştirme araçlarını da içerir.
2. RAM ve disk arasında ne fark var? **Cevap:** RAM çalışma belleği, disk kalıcı depolamadır.
3. Commit yaptığında kod GitHub'a gider mi? **Cevap:** Hayır, push gerekir.
4. Bir programın doğru derlenmesi doğru çalışacağını kanıtlar mı? **Cevap:** Hayır, test ve gereksinim doğrulaması gerekir.

**Geçiş kriteri:** Kendi bilgisayarında yeni console projesini sıfırdan oluşturabiliyor, çalıştırabiliyor, hata mesajından yanlış satırı bulabiliyor ve değişiklikleri Git ile kaydedebiliyorsan sonraki derse geç.

---
[Sonraki ders →](01-csharp-temelleri.md) · [İlerleme takibi](../PROGRESS.md)
