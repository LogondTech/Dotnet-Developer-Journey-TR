using Shop.Domain;
using Xunit;
namespace Shop.Tests;
public class CartTests
{
    [Theory]
    [InlineData(249,249)]
    [InlineData(250,225)]
    [InlineData(300,270)]
    public void DiscountBoundaries(int amount,int expected)=>Assert.Equal((decimal)expected,new ThresholdDiscount().Apply(amount));
    [Fact] public void CartTotal()
    {
        var cart=new Cart(new ThresholdDiscount());
        cart.Add(new CartLine("Kitap",120m,2));
        cart.Add(new CartLine("Kalem",20m,3));
        Assert.Equal(300m,cart.Subtotal);
        Assert.Equal(270m,cart.Total);
    }
    [Fact] public void ZeroQuantityThrows()=>Assert.Throws<ArgumentOutOfRangeException>(()=>new CartLine("Kitap",120m,0));
    [Fact] public void EmptyCart()=>Assert.Equal(0m,new Cart(new NoDiscount()).Total);
    [Fact] public void NegativePriceThrows()=>Assert.Throws<ArgumentOutOfRangeException>(()=>new CartLine("Kitap",-1m,1));
    [Fact] public void EmptyNameThrows()=>Assert.Throws<ArgumentException>(()=>new CartLine("",1m,1));
}
