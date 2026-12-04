using Confluent.Kafka;
const string topic="orders";
string broker=Environment.GetEnvironmentVariable("KAFKA_BOOTSTRAP") ?? "localhost:9092";
if(args.Contains("send"))
{
    using var producer=new ProducerBuilder<string,string>(new ProducerConfig { BootstrapServers=broker,EnableIdempotence=true }).Build();
    var result=await producer.ProduceAsync(topic,new Message<string,string>{Key="order-42",Value=$"OrderCreated:{Guid.NewGuid()}"});
    Console.WriteLine(result.TopicPartitionOffset);
}
else
{
    using var consumer=new ConsumerBuilder<string,string>(new ConsumerConfig{
        BootstrapServers=broker,GroupId="journey-lab",AutoOffsetReset=AutoOffsetReset.Earliest,EnableAutoCommit=false
    }).Build();
    consumer.Subscribe(topic);
    using var cts=new CancellationTokenSource();
    Console.CancelKeyPress+=(_,e)=>{e.Cancel=true;cts.Cancel();};
    try
    {
        while(!cts.IsCancellationRequested)
        {
            var message=consumer.Consume(cts.Token);
            Console.WriteLine(message.Message.Value);
            consumer.Commit(message);
        }
    }
    catch(OperationCanceledException) when(cts.IsCancellationRequested) {}
    finally {consumer.Close();}
}
