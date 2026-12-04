using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
var factory = new ConnectionFactory { HostName = Environment.GetEnvironmentVariable("RABBIT_HOST") ?? "localhost" };
await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();
await channel.QueueDeclareAsync("orders", durable:true,exclusive:false,autoDelete:false,arguments:null);
if(args.Contains("send"))
{
    await channel.BasicPublishAsync(exchange:"",routingKey:"orders",body:Encoding.UTF8.GetBytes($"OrderCreated:{Guid.NewGuid()}"));
}
else
{
    var consumer = new AsyncEventingBasicConsumer(channel);
    consumer.ReceivedAsync += async (_,ea)=>{
        Console.WriteLine(Encoding.UTF8.GetString(ea.Body.Span));
        await channel.BasicAckAsync(ea.DeliveryTag,multiple:false);
    };
    await channel.BasicConsumeAsync("orders",autoAck:false,consumer:consumer);
    Console.WriteLine("Çıkmak için Enter");
    Console.ReadLine();
}
