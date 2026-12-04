# 🚀 Sıfırdan .NET Developer Journey — Türkçe

> C# temellerinden ASP.NET Core, EF Core, dağıtık sistemler ve system design'a. Başlangıç seviyesinden ileri kavramlara kadar, aynı kitapçı senaryosu ile adım adım.

![Öğrenme rotası](assets/roadmap.svg)

Bu depo görseldeki merdiveni temel alır. Görselde Kubernetes iki kez yazılmış; numaralar 07'den 09'a geçiyor ve Authentication, Web API'den önce geliyor. Öğrenme sırasını daha anlaşılır yapmak için LINQ/async'i ayırdım, HTTP/API ve veritabanı temellerini JWT'den önce aldım, SQL ve Git'i ekledim. **.NET 10 LTS** hedeflenir. Kod örnekleri C# ile; açıklamalar Türkçe. Eski .NET Core 3.1 yerine modern .NET kullanılır.

## Başlamadan

- [SDK kurulumu ve ilk komutlar](docs/00-baslangic.md). Gereken: .NET 10 SDK, IDE, Git. Docker, kind, kubectl, Azure CLI ileri lab'larda isteğe bağlıdır.
- Önce ders dosyasını oku, kodu elle yaz, çalıştır, boz, düzelt. Her ders sonunda egzersizi çöz; cevap ipucuna sonra bak.
- Her gün 45–90 dk, haftada 5 gün örnek bir çalışma ritmidir. Süre tahminidir; ihtiyaca göre yavaşla. Bu kaynak eğitim amaçlıdır, uzmanlık garantisi değildir.

## Müfredat

| Bölüm | Konu | Seviye / önerilen süre |
|---:|---|---|
| 00 | [Sıfırdan başlangıç: .NET, SDK ve Git](docs/00-baslangic.md) | Başlangıç · 1–2 gün |
| 01 | [C# temelleri: değişken, koşul, döngü, metot](docs/01-csharp-temelleri.md) | Başlangıç · 1–2 gün |
| 02 | [OOP: nesne yönelimli programlama](docs/02-oop.md) | Başlangıç · 1–2 gün |
| 03 | [Exception handling: hataları yönetmek](docs/03-exception-handling.md) | Başlangıç · 1–2 gün |
| 04 | [Testing ve Debugging](docs/04-testing-debugging.md) | Başlangıç · 1–2 gün |
| 05 | [Dependency Injection (DI)](docs/05-dependency-injection.md) | Orta · 2–4 gün |
| 06 | [SOLID: sürdürülebilir tasarım](docs/06-solid.md) | Orta · 2–4 gün |
| 07 | [LINQ: koleksiyonları sorgulamak](docs/07-linq.md) | Orta · 2–4 gün |
| 08 | [Asenkron programlama: async, await, Task](docs/08-async-await.md) | Orta · 2–4 gün |
| 09 | [HTTP, REST ve ASP.NET Core Web API](docs/09-http-web-api.md) | Orta · 2–4 gün |
| 10 | [SQL ve Entity Framework Core](docs/10-sql-ef-core.md) | Orta · 2–4 gün |
| 11 | [Authentication, Authorization ve JWT](docs/11-auth-jwt.md) | Orta · 2–4 gün |
| 12 | [Microservices: monolitten dağıtık sisteme](docs/12-microservices.md) | İleri · 3–5 gün |
| 13 | [Message Brokers: RabbitMQ ve Kafka](docs/13-message-brokers.md) | İleri · 3–5 gün |
| 14 | [Docker: imaj ve container](docs/14-docker.md) | İleri · 3–5 gün |
| 15 | [Kubernetes: container orkestrasyonu](docs/15-kubernetes.md) | İleri · 3–5 gün |
| 16 | [Cloud ve Azure](docs/16-azure-cloud.md) | İleri · 3–5 gün |
| 17 | [System Design: ölçek, güvenilirlik ve mimari](docs/17-system-design.md) | İleri · 3–5 gün |
| 18 | [Bitirme projesi: Shop API ve portföy](docs/18-bitirme-projesi.md) | İleri · 3–5 gün |

## Hızlı çalıştırma (depo kökünde)

```bash
dotnet --version
dotnet run --project src/Basics
dotnet run --project src/Concepts -- oop
dotnet run --project src/Concepts -- exceptions
dotnet run --project src/Concepts -- di
dotnet run --project src/Concepts -- linq
dotnet run --project src/Concepts -- async
dotnet test tests/Shop.Tests/Shop.Tests.csproj
```

`dotnet run --project src/HelloApi -- --urls http://localhost:5051` ile basit API. `Shop.Api` için [JWT dersi](docs/11-auth-jwt.md) ile test tokeni oluştur. NuGet restore için internet gerekir. .NET 10 paketlerinde güncel patch almak için `10.0.*` kullanıldı; üretimde doğrulanmış patch ve lock file ile sabitle. RabbitMQ, Kafka ve test paketleri örnek sabit sürümlerle verilmiştir, kullanmadan önce güvenlik güncellemelerini kontrol et.

## Depo yapısı

```text
README.md                     eğitim giriş sayfası
DotnetJourney.slnx             .NET solution
assets/                        SVG diyagramlar ve temsili grafikler
docs/                          19 Türkçe ders (00–18)
src/Basics/                    ilk konsol uygulaması
src/Shop.Domain/               sepet iş kuralları
src/Concepts/                  OOP, DI, LINQ, async, exception
src/HelloApi/                  HTTP + Docker lab
src/Shop.Api/                  SQLite CRUD + JWT + OpenAPI
src/Inventory.Api/             örnek stok servisi
src/Orders.Api/                HTTP ile stok çağıran servis
src/RabbitLab/                 RabbitMQ producer/consumer
src/KafkaLab/                  Kafka producer/consumer
tests/Shop.Tests/              xUnit ve integration test
deploy/k8s/                    yerel kind Deployment + Service
.github/workflows/ci.yml        otomatik build ve test
```

## Çalışma planı

| Hafta | Hedef | Çıktı |
|---|---|---|
| 1–2 | 00–03 | Konsol hesaplama + OOP sepet |
| 3 | 04–06 | Unit test + DI + SOLID |
| 4 | 07–08 | LINQ ve asenkron örnek |
| 5–6 | 09–11 | HTTP + SQL/EF + JWT korumalı CRUD |
| 7 | 12–13 | İki servis ve mesajlaşma |
| 8 | 14–15 | Container ve yerel Kubernetes |
| 9 | 16–17 | Cloud ve sistem tasarımı |
| 10–12 | 18 | Portföy projesi, test ve iyileştirme |

[İlerleme takibi](PROGRESS.md) · [Kaynakça](SOURCES.md) · [Sözlük ve sorun giderme](GLOSSARY.md) · [GitHub'a yükleme](PUBLISH.md)

**Doğrulama durumu:** Eğitim için kod ve diyagramlar hazırlandı. Hazırlama ortamında .NET SDK/Docker olmadığından build, test, broker, Kubernetes ve cloud çalıştırılmadı. CI tanımı doğrulamayı kolaylaştırır; başarı sonucu henüz yoktur. Demo projeleri production-ready değildir. Cloud komutları isteğe bağlıdır ve ücret oluşturabilir. Gizli bilgileri commit etme.