# 13 — Message Brokers: RabbitMQ ve Kafka

[🏠 Müfredat](../README.md) · [← Önceki ders](12-microservices.md)

## Mesajlaşma mantığı
Producer mesajı gönderir, broker saklar/yönlendirir, consumer işler. Sipariş kaydedildikten sonra e-posta göndermek isteğin tamamlanmasını bekletmek zorunda değildir.

```mermaid
flowchart LR
 P[Sipariş Producer] --> R[RabbitMQ Exchange]
 R --> Q[Queue]
 Q --> C[Consumer]
 C -. ACK .-> Q
 K[Kafka Producer] --> T[Topic / Partitions]
 T --> G[Consumer Group]
```

| RabbitMQ | Kafka |
|---|---|
| Exchange ile queue yönlendirme | Partition'lı topic logu |
| İş kuyruğu ve yönlendirme | Olay akışı ve yeniden okuma |
| ACK ile teslimat yönetimi | Offset ile okuma konumu |
Her iki araç farklı kullanım biçimlerini destekler; seçim yük, teslimat ve işletim ihtiyacına göre yapılır.

## RabbitMQ laboratuvarı
```bash
docker run --rm -d --name rabbit-lab -p 127.0.0.1:5672:5672 -p 127.0.0.1:15672:15672 rabbitmq:4-management
dotnet new console -n RabbitLab
cd RabbitLab
dotnet add package RabbitMQ.Client --version 7.1.2
```
Program.cs:
```csharp
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
var factory = new ConnectionFactory { HostName = "localhost" };
await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();
await channel.QueueDeclareAsync("orders", durable: true, exclusive: false, autoDelete: false, arguments: null);
if (args.Contains("send"))
{
    await channel.BasicPublishAsync(exchange: "", routingKey: "orders",
        body: Encoding.UTF8.GetBytes("OrderCreated:42"));
}
else
{
    var consumer = new AsyncEventingBasicConsumer(channel);
    consumer.ReceivedAsync += async (_, ea) =>
    {
        Console.WriteLine(Encoding.UTF8.GetString(ea.Body.Span));
        await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
    };
    await channel.BasicConsumeAsync("orders", autoAck: false, consumer: consumer);
    Console.ReadLine();
}
```
Bir terminalde dotnet run, diğerinde dotnet run -- send. Yerel guest erişimi yalnız lab içindir. Üretimde publisher confirms, kalıcı mesajlar, TLS, yetki, retry ve dead-letter stratejisi gerekir.

## Kafka laboratuvarı
Yerel Kafka broker çalıştır (resmî quickstart bağlantısı aşağıda). C# için Confluent.Kafka paketi kullan:
```csharp
using Confluent.Kafka;
using var producer = new ProducerBuilder<string, string>(
    new ProducerConfig { BootstrapServers = "localhost:9092" }).Build();
await producer.ProduceAsync("orders",
    new Message<string, string> { Key = "42", Value = "OrderCreated" });
```
ConsumerConfig'te BootstrapServers, GroupId, AutoOffsetReset tanımlanır; ConsumerBuilder ile oluştur, Subscribe("orders"), Consume(token) ile oku, işlem başarıyla bittiğinde offset commit et (manuel commit ayarlarıyla). Aynı key genellikle aynı partition'a gider; sıra garantisi partition içindedir.

## Alıştırma
Mesaja EventId ekle; aynı EventId iki kez gelirse iş etkisini tekrarlamayan tasarım yap. Consumer çöküşünü simüle et. Kafka retention ve RabbitMQ ACK farkını açıkla.
Kaynaklar: [RabbitMQ .NET](https://www.rabbitmq.com/client-libraries/dotnet-api-guide), [Kafka quickstart](https://kafka.apache.org/quickstart/).


---

## Derinlemesine 1 — Mesajın yaşam döngüsü

Bir kitap sipariş edildiğinde kullanıcıya HTTP cevabı dönmeden e-posta göndermeyi beklersen mail sunucusunun gecikmesi siparişi yavaşlatır. Mesajlaşma bu yan işi ayırabilir. Producer olay üretir, broker kabul eder, consumer işler. Ancak broker'a yazmak işin tamamlandığı anlamına gelmez. Publisher confirm broker'ın kabulünü; consumer ACK tüketicinin teslimatı işlediğini bildirir. İş anlamında başarılı olma ayrı bir konudur.

### RabbitMQ kavramlarını ayır

Exchange routing key ve binding üzerinden mesajı queue'ya yönlendirir. Direct tam routing key eşleşmesi, fanout bağlı tüm queue'lar, topic desen eşleşmesi gibi yaklaşımlar sağlar. Default exchange queue adıyla yönlendirme sunar. Durable queue restart sonrası tanımı korumak içindir; mesajın kalıcılık ayarı ve confirm da ayrıca önemlidir. Prefetch consumer'ın ACK vermeden elinde tutabileceği teslimat sayısını sınırlar. Consumer çökerse ACK verilmemiş teslimat yeniden gelebilir.

```mermaid
flowchart LR
 P[Order producer] --> X["Exchange: orders"]
 X -->|order.created| Q1[Email queue]
 X -->|order.created| Q2[Analytics queue]
 Q1 --> C1[Email worker]
 Q2 --> C2[Analytics worker]
 Q1 -. başarısız teslimat .-> DLQ[Dead letter queue]
```

### JSON mesajı tasarla

```json
{
  "eventId": "a5275309-8878-4ef9-8b7e-1fae26d6d7b1",
  "eventType": "OrderCreated",
  "schemaVersion": 1,
  "orderId": 42,
  "occurredAt": "2026-01-01T12:00:00Z"
}
```

EventId teslimat tekrarını ayıklamak içindir; OrderId iş kaydını bulur. Kişisel veriyi gereksiz yayınlama. Eski tüketiciler yeni opsiyonel alanları tolere etmeli. Consumer'da payload doğrula, event tipini kontrol et, işlemi tamamladıktan sonra ACK ver. Poison message sürekli exception üretiyorsa sınırlı retry sonrası DLQ'ya taşı; sonsuz requeue döngüsü üretme.

### Idempotent consumer mantığı

```csharp
// Eğitim amaçlı process içi dedup; restart ve çoklu replica için yeterli değil.
var seen = new HashSet<Guid>();
var messageId = Guid.NewGuid();
if (seen.Add(messageId))
    Console.WriteLine("İşle");
if (!seen.Add(messageId))
    Console.WriteLine("Tekrarı atla");
```

Gerçek çözümde Inbox tablosu EventId unique constraint taşır. İş değişikliği ve Inbox insert aynı transaction içinde olmalı; işlem başarısızsa ikisi de rollback. İki worker aynı anda aynı EventId'yi işlerse DB benzersizlik kuralı ikinciyi engeller. E-posta gibi harici etki transaction'a katılamıyorsa sağlayıcının idempotency desteği veya ayrı outbox yaklaşımı gerekir.

## Derinlemesine 2 — Kafka'nın log modeli

Kafka topic bir veya daha fazla partition'dan oluşur. Her partition append-only log gibi davranır ve kayıtlar offset ile konumlanır. Consumer group'ta aynı partition aynı anda bir group üyesine atanır; farklı gruplar aynı olayları bağımsız okuyabilir. Partition sayısı aynı gruptaki paralel tüketim üst sınırını etkiler. Retention süre/boyut politikası eski kayıtları kaldırabilir. Compaction key'in son değerlerini korumaya yönelik farklı bir politikadır.

```mermaid
flowchart LR
 P[Producer] --> A["Partition 0: offset 0,1,2"]
 P --> B["Partition 1: offset 0,1,2"]
 A --> C[Group A / Consumer 1]
 B --> D[Group A / Consumer 2]
 A --> E[Group B]
 B --> E
```

OrderId'yi key yaparsan aynı partition stratejisi korunduğu sürece aynı sipariş olaylarının sıralanmasına yardımcı olur. Bütün topic için global sıra garantisi varsayma. Consumer offset commit işin hangi noktaya kadar okunduğunu kaydeder. Önce commit sonra işleme crash olursa olay atlanabilir; önce iş sonra commit crash olursa tekrar işlenebilir. Kafka transactions belirli Kafka içi akışlarda atomiklik sağlar, dış DB etkilerini kendiliğinden exactly-once yapmaz.

### Kafka consumer örneği

```csharp
using Confluent.Kafka;
using var consumer = new ConsumerBuilder<string,string>(new ConsumerConfig
{
    BootstrapServers = "localhost:9092",
    GroupId = "orders-lab",
    AutoOffsetReset = AutoOffsetReset.Earliest,
    EnableAutoCommit = false
}).Build();
consumer.Subscribe("orders");
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };
try
{
    while (!cts.IsCancellationRequested)
    {
        var result = consumer.Consume(cts.Token);
        Console.WriteLine($"{result.Message.Key}: {result.Message.Value}");
        // Gerçek iş değişikliği başarılı olduktan sonra commit.
        consumer.Commit(result);
    }
}
catch (OperationCanceledException) when (cts.IsCancellationRequested) { }
finally { consumer.Close(); }
```

Bu örnek için yerel broker ve Confluent.Kafka NuGet paketi gerekir. Rebalance sırasında commit başarısız olabilir; üretimde hata yönetimi ve idempotency planla. Console.WriteLine gerçek iş transaction'ı değildir.

## Derinlemesine 3 — Hangi broker, hangi garanti?

| Senaryo | Düşünülmesi gereken |
|---|---|
| Bağımsız mail iş kuyruğu | Queue, ACK, retry, DLQ |
| Geçmiş olayları tekrar analiz | Kafka retention ve offset |
| Aynı sipariş olay sırası | Routing/partition key ve concurrency |
| Büyük mesaj | Broker yerine object storage referansı |
| Ağ kesintisi | Confirm, retry ve duplicate yönetimi |
| Tüketici yavaş | Queue depth, consumer lag, backpressure |

İzleme metrikleri: publish başarısızlıkları, ready/unacked queue depth, Kafka consumer lag, retry/DLQ sayısı, işleme gecikmesi. Mesajları sonsuza kadar tutmak maliyet ve gizlilik riski doğurur. Broker erişimini ağ, TLS ve en az yetkili credentials ile sınırla.

### Uygulama ve sınav

RabbitMQ lab'da consumer kapalıyken mesaj üret, consumer açınca al. ACK öncesi consumer kapanışını simüle et (yalnız kendi yerel lab ortamında). Kafka'da farklı GroupId ile olayları yeniden oku. EventId tekrarına karşı inbox tasarla. Soru: Queue ACK ile Kafka offset aynı mı? İkisi ilerleme/teslimat yönetimi sağlar ancak veri saklama ve tüketim modeli farklıdır. Broker confirm işin tamamlandığını kanıtlar mı? Hayır.

**Geçiş kriteri:** Her iki producer/consumer'ı yerelde çalıştır, duplicate senaryosunu göster, retry sınırı ve DLQ planını yaz.

---
[Sonraki ders →](14-docker.md) · [İlerleme takibi](../PROGRESS.md)
