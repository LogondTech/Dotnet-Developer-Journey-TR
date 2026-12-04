using Microsoft.Extensions.DependencyInjection;
using Shop.Domain;
switch (args.FirstOrDefault() ?? "oop")
{
    case "oop":
        var cart = new Cart(new ThresholdDiscount());
        cart.Add(new CartLine("Kitap",120m,2));
        cart.Add(new CartLine("Kalem",20m,3));
        Console.WriteLine($"{cart.Subtotal} -> {cart.Total}");
        break;
    case "exceptions":
        try { _ = new CartLine("Kitap",120m,0); }
        catch (ArgumentOutOfRangeException e) { Console.WriteLine($"Geçersiz: {e.ParamName}"); }
        finally { Console.WriteLine("Bitti"); }
        break;
    case "di":
        var services = new ServiceCollection();
        services.AddSingleton<IDiscountPolicy, ThresholdDiscount>();
        services.AddTransient<Cart>();
        using (var provider = services.BuildServiceProvider())
        {
            var c = provider.GetRequiredService<Cart>();
            c.Add(new CartLine("Kitap",300m,1));
            Console.WriteLine(c.Total);
        }
        break;
    case "linq":
        var products = new[] { new Product("Kitap",120),new Product("Kalem",20),new Product("Çanta",300) };
        Console.WriteLine(string.Join(", ",products.Where(p=>p.Price>=100).OrderBy(p=>p.Price).Select(p=>p.Name)));
        break;
    case "async":
        using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3)))
        {
            var prices = await Task.WhenAll(GetPriceAsync(120m,cts.Token),GetPriceAsync(20m,cts.Token));
            Console.WriteLine(prices.Sum());
        }
        break;
    default: Console.WriteLine("oop | exceptions | di | linq | async"); break;
}
static async Task<decimal> GetPriceAsync(decimal price,CancellationToken ct)
{
    await Task.Delay(300,ct);
    return price;
}
record Product(string Name,decimal Price);
