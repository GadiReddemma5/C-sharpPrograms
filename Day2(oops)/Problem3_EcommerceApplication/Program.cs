using System;

// Abstract Base Class
abstract class Product
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }

    // Encapsulation
    protected double Price;

    public Product(int productId, string productName, double price)
    {
        ProductId = productId;
        ProductName = productName;
        Price = price;
    }

    // Abstract Method
    public abstract double CalculateDiscount();

    public void DisplayProduct()
    {
        double discount = CalculateDiscount();
        double finalPrice = Price - discount;

        Console.WriteLine(ProductName);
        Console.WriteLine($"Original Price : {Price}");
        Console.WriteLine($"Discount Amount : {discount}");
        Console.WriteLine($"Final Price : {finalPrice}");
        Console.WriteLine();
    }
}

// Electronics Class
class Electronics : Product
{
    public Electronics(int productId, string productName, double price)
        : base(productId, productName, price)
    {
    }

    public override double CalculateDiscount()
    {
        return Price * 0.10; // 10%
    }
}

// Clothing Class
class Clothing : Product
{
    public Clothing(int productId, string productName, double price)
        : base(productId, productName, price)
    {
    }

    public override double CalculateDiscount()
    {
        return Price * 0.20; // 20%
    }
}

// Grocery Class
class Grocery : Product
{
    public Grocery(int productId, string productName, double price)
        : base(productId, productName, price)
    {
    }

    public override double CalculateDiscount()
    {
        return Price * 0.05; // 5%
    }
}

class Program
{
    static void Main()
    {
        Product p1 = new Electronics(111, "Laptop", 60000);
        Product p2 = new Clothing(112, "T-Shirt", 400);
        Product p3 = new Grocery(113, "Rice Bag", 2500);

        p1.DisplayProduct();
        p2.DisplayProduct();
        p3.DisplayProduct();
    }
}