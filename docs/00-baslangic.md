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
[Sonraki ders →](01-csharp-temelleri.md) · [İlerleme takibi](../PROGRESS.md)
