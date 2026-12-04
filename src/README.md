# Çalıştırılabilir laboratuvarlar

.NET 10 SDK kurulu olmalı. Tüm komutları depo kökünden çalıştır.

| Proje | Komut | Beklenen |
|---|---|---|
| Basics | `dotnet run --project src/Basics` | 300 toplam, 270 indirimli |
| Concepts | `dotnet run --project src/Concepts -- oop` | 300 -> 270 |
| Concepts | `dotnet run --project src/Concepts -- exceptions` | Geçersiz adet ve Bitti |
| Concepts | `dotnet run --project src/Concepts -- di` | 270 |
| Concepts | `dotnet run --project src/Concepts -- linq` | Kitap, Çanta |
| Concepts | `dotnet run --project src/Concepts -- async` | 140 |
| HelloApi | `dotnet run --project src/HelloApi --urls http://localhost:5050` | GET /health, /products |
| Shop.Api | `dotnet run --project src/Shop.Api` | SQLite CRUD ve JWT |
| Inventory.Api | `dotnet run --project src/Inventory.Api --urls http://localhost:5051` | GET /stock/1 |
| Orders.Api | `dotnet run --project src/Orders.Api --urls http://localhost:5052` | GET /availability/1 |
| RabbitLab | `dotnet run --project src/RabbitLab -- send` | Yerel RabbitMQ gerekir |
| KafkaLab | `dotnet run --project src/KafkaLab -- send` | Yerel Kafka gerekir |

## Shop API

```bash
cd src/Shop.Api
dotnet user-jwts create --role Admin
dotnet run
```
Tokenı yalnız yerel HTTP istemcine gir. .http dosyası istek örnekleri içerir; gerçek token commit etme. GET /products ve /health herkese açık; yazma işlemleri Admin gerektirir. Bu örnek katalog CRUD'dur, tam sipariş/ödeme sistemi değildir. Development ortamında EnsureCreated şema kurar; migration denemek için yeni DB ve EnsureCreated=false ayarı kullan.

## Broker labları

[13. ders](../docs/13-message-brokers.md) yerel broker kurulumunu anlatır. Producer için send argümanı, consumer için argümansız çalıştır. Üretim güvenliği, confirm, kalıcı dedup ve DLQ burada eksiksiz uygulanmaz.

## Docker ve kind

```bash
docker build -t journey-hello:local src/HelloApi
docker run --rm -p 127.0.0.1:5050:8080 journey-hello:local
# Docker labını durdurduktan sonra:
kind create cluster --name journey
kind load docker-image journey-hello:local --name journey
kubectl apply -f deploy/k8s/hello.yaml
kubectl rollout status deployment/journey-hello
kubectl port-forward svc/journey-hello 5050:80
```
GET /health ile kontrol et; lab bitince kind delete cluster --name journey.

## Test
```bash
dotnet restore DotnetJourney.slnx
dotnet build DotnetJourney.slnx
dotnet test tests/Shop.Tests/Shop.Tests.csproj
```
Kodlar eğitim örneğidir; doğrulanmış çalışma sonucu için CI durumuna ve yerel testlere bak.
