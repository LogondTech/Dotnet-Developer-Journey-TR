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
[Sonraki ders →](14-docker.md) · [İlerleme takibi](../PROGRESS.md)
