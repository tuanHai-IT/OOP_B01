using System;
using System.Collections.Generic;

public class Product
{
    public string Name { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }

    public Product(string name, double price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public override string ToString()
    {
        return $"{Name} - Giá: {Price} VND - Số lượng: {Quantity}";
    }
}

public class Supermarket
{
    public List<Product> Products { get; private set; }

    public Supermarket()
    {
        Products = new List<Product>();
    }

    public void AddProduct(Product product)
    {
        Products.Add(product);
    }

    public void Restock(string productName, int amount)
    {
        var product = Products.Find(p => p.Name == productName);
        if (product != null)
        {
            product.Quantity += amount;
            Console.WriteLine($"✅ Đã bổ sung {amount} {productName}. Số lượng mới: {product.Quantity}");
        }
        else
        {
            Console.WriteLine("❌ Không tìm thấy sản phẩm.");
        }
    }

    public void ShowProducts()
    {
        Console.WriteLine("\n===== Danh sách sản phẩm trong siêu thị =====");
        foreach (var product in Products)
        {
            Console.WriteLine(product);
        }
    }
}

public class ShoppingCart
{
    private List<(Product product, int quantity)> items;
    private Supermarket supermarket;

    public ShoppingCart(Supermarket market)
    {
        supermarket = market;
        items = new List<(Product, int)>();
    }

    public void AddToCart(string productName, int quantity)
    {
        var product = supermarket.Products.Find(p => p.Name == productName);

        if (product == null)
        {
            Console.WriteLine("❌ Sản phẩm không tồn tại!");
            return;
        }

        if (quantity <= 0 || quantity > product.Quantity)
        {
            Console.WriteLine("❌ Số lượng không hợp lệ hoặc vượt quá kho!");
            return;
        }

        items.Add((product, quantity));
        Console.WriteLine($"✅ Đã thêm {quantity} {productName} vào giỏ hàng.");
    }

    public void Checkout()
    {
        if (items.Count == 0)
        {
            Console.WriteLine("❌ Giỏ hàng trống!");
            return;
        }

        double total = 0;
        foreach (var (product, quantity) in items)
        {
            total += product.Price * quantity;
            product.Quantity -= quantity;
        }

        Console.WriteLine($"💰 Tổng số tiền: {total} VND");
        items.Clear();
    }

    public void Checkout(string voucher)
    {
        if (items.Count == 0)
        {
            Console.WriteLine("❌ Giỏ hàng trống!");
            return;
        }

        double total = 0;
        foreach (var (product, quantity) in items)
        {
            total += product.Price * quantity;
            product.Quantity -= quantity;
        }

        int discountPercent = 0;
        if (voucher.StartsWith("REDUCE") && int.TryParse(voucher.Substring(6), out int percent))
        {
            discountPercent = percent;
        }

        double discountAmount = total * discountPercent / 100.0;
        double finalTotal = total - discountAmount;

        Console.WriteLine($"💰 Tổng trước giảm: {total} VND");
        Console.WriteLine($"🔻 Giảm {discountPercent}%: -{discountAmount} VND");
        Console.WriteLine($"✅ Tổng sau giảm: {finalTotal} VND");

        items.Clear();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Supermarket market = new Supermarket();
        market.AddProduct(new Product("Táo", 20000, 50));
        market.AddProduct(new Product("Chuối", 15000, 30));
        market.AddProduct(new Product("Sữa", 30000, 20));

        ShoppingCart cart = new ShoppingCart(market);

        while (true)
        {
            Console.WriteLine("===== MENU =====");
            Console.WriteLine("1. Xem danh sách sản phẩm");
            Console.WriteLine("2. Thêm sản phẩm vào giỏ");
            Console.WriteLine("3. Thanh toán (không voucher)");
            Console.WriteLine("4. Thanh toán (có voucher)");
            Console.WriteLine("5. Bổ sung hàng vào kho");
            Console.WriteLine("0. Thoát");
            Console.WriteLine("================");
            Console.Write("Chọn chức năng: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    market.ShowProducts();
                    break;
                case "2":
                    Console.Write("Nhập tên sản phẩm: ");
                    string name = Console.ReadLine();
                    Console.Write("Nhập số lượng: ");
                    if (int.TryParse(Console.ReadLine(), out int qty))
                    {
                        cart.AddToCart(name, qty);
                    }
                    else
                    {
                        Console.WriteLine("❌ Số lượng không hợp lệ!");
                    }
                    break;
                case "3":
                    cart.Checkout();
                    break;
                case "4":
                    Console.Write("Nhập mã voucher (VD: REDUCE10): ");
                    string voucher = Console.ReadLine();
                    cart.Checkout(voucher);
                    break;
                case "5":
                    Console.Write("Nhập tên sản phẩm: ");
                    string restockName = Console.ReadLine();
                    Console.Write("Nhập số lượng bổ sung: ");
                    if (int.TryParse(Console.ReadLine(), out int restockQty))
                    {
                        market.Restock(restockName, restockQty);
                    }
                    else
                    {
                        Console.WriteLine("❌ Số lượng không hợp lệ!");
                    }
                    break;
                case "0":
                    Console.WriteLine("👋 Tạm biệt!");
                    return;
                default:
                    Console.WriteLine("❌ Lựa chọn không hợp lệ!");
                    break;
            }
        }
    }
}
/*
using System;
using System.Collections.Generic;

// 1. Struct Point
public struct Point
{
    public double X { get; set; }
    public double Y { get; set; }

    public Point(double x, double y)
    {
        X = x;
        Y = y;
    }

    public override string ToString()
    {
        return $"({X}, {Y})";
    }
}

// 2. Struct Vector2
public struct Vector2
{
    public Point Start { get; set; }
    public Point End { get; set; }

    public Vector2(Point start, Point end)
    {
        Start = start;
        End = end;
    }

    // 3. Xác định tọa độ vector
    public (double X, double Y) Coordinates()
    {
        return (End.X - Start.X, End.Y - Start.Y);
    }

    // 4. Vector tổng
    public static Vector2 Add(Vector2 v1, Vector2 v2)
    {
        var (x1, y1) = v1.Coordinates();
        var (x2, y2) = v2.Coordinates();
        return new Vector2(new Point(0, 0), new Point(x1 + x2, y1 + y2));
    }

    // 5. Tích vô hướng
    public static double DotProduct(Vector2 v1, Vector2 v2)
    {
        var (x1, y1) = v1.Coordinates();
        var (x2, y2) = v2.Coordinates();
        return x1 * x2 + y1 * y2;
    }

    public override string ToString()
    {
        var (x, y) = Coordinates();
        return $"Vector({x}, {y})";
    }
}

// 6. Chương trình chính
class Program
{
    static void Main()
    {
        // Tạo List chứa 3 điểm
        List<Point> points = new List<Point>
        {
            new Point(1, 2),
            new Point(4, 6),
            new Point(-2, 5)
        };

        Console.WriteLine("📌 Danh sách các điểm:");
        foreach (var p in points)
        {
            Console.WriteLine(p);
        }

        // Tạo 3 vector từ các cặp point
        Vector2 v1 = new Vector2(points[0], points[1]);
        Vector2 v2 = new Vector2(points[1], points[2]);
        Vector2 v3 = new Vector2(points[0], points[2]);

        Console.WriteLine("\n📌 Các vector:");
        Console.WriteLine($"v1: {v1}");
        Console.WriteLine($"v2: {v2}");
        Console.WriteLine($"v3: {v3}");

        // 3. Tọa độ vector
        Console.WriteLine("\n📌 Tọa độ các vector:");
        Console.WriteLine($"v1: {v1.Coordinates()}");
        Console.WriteLine($"v2: {v2.Coordinates()}");
        Console.WriteLine($"v3: {v3.Coordinates()}");

        // 4. Vector tổng
        Vector2 sum_v1_v2 = Vector2.Add(v1, v2);
        Console.WriteLine($"\n📌 Vector tổng v1 + v2 = {sum_v1_v2}");

        // 5. Tích vô hướng
        double dot_v1_v2 = Vector2.DotProduct(v1, v2);
        Console.WriteLine($"\n📌 Tích vô hướng v1 . v2 = {dot_v1_v2}");
    }
}
*/