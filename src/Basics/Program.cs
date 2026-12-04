Console.Write("Adın: ");
string name = Console.ReadLine() ?? "Öğrenci";
Console.WriteLine($"Merhaba, {name}!");
var cart = new List<(string Name, decimal Price, int Quantity)>
{
    ("Kitap", 120m, 2), ("Kalem", 20m, 3)
};
decimal total = 0;
foreach (var item in cart)
{
    decimal line = item.Price * item.Quantity;
    total += line;
    Console.WriteLine($"{item.Name}: {line}");
}
Console.WriteLine($"Toplam: {total}");
Console.WriteLine($"İndirimli: {Discount(total)}");
Console.Write("Adet: ");
if (int.TryParse(Console.ReadLine(), out int qty) && qty > 0)
    Console.WriteLine($"Geçerli adet: {qty}");
else Console.WriteLine("Pozitif bir tam sayı gir.");
static decimal Discount(decimal amount) => amount >= 250m ? amount * 0.90m : amount;
