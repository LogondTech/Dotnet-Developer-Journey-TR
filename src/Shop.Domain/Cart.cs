namespace Shop.Domain;
public sealed record CartLine
{
    public string Name { get; }
    public decimal UnitPrice { get; }
    public int Quantity { get; }
    public decimal Total => UnitPrice * Quantity;
    public CartLine(string name, decimal unitPrice, int quantity)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Ürün adı zorunlu.", nameof(name));
        if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        Name = name; UnitPrice = unitPrice; Quantity = quantity;
    }
}
public interface IDiscountPolicy { decimal Apply(decimal total); }
public sealed class ThresholdDiscount : IDiscountPolicy
{
    public decimal Apply(decimal total) => total >= 250m ? total * 0.90m : total;
}
public sealed class NoDiscount : IDiscountPolicy
{
    public decimal Apply(decimal total) => total;
}
public sealed class Cart(IDiscountPolicy discount)
{
    private readonly List<CartLine> lines = [];
    public IReadOnlyList<CartLine> Lines => lines.AsReadOnly();
    public void Add(CartLine line) => lines.Add(line ?? throw new ArgumentNullException(nameof(line)));
    public decimal Subtotal => lines.Sum(x => x.Total);
    public decimal Total => discount.Apply(Subtotal);
}
