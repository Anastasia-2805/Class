using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class
{
   public interface IProduct
    {
        string Name { get; }
        decimal Price { get; }

        decimal GetDiscountedPrice(decimal discountPercent);
    }

   

    public abstract class Product : IProduct
    {
        private string name;
        private decimal price;

        public string Name => name;
        public decimal Price => price;

        public Product(string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Назва товару не може бути порожньою");

            if (price < 0)
                throw new ArgumentException("Ціна не може бути відємною");

            this.name = name;
            this.price = price;
        }

        public decimal GetDiscountedPrice(decimal discountPercent)
        {
            return price - (price * discountPercent / 100);
        }

        public abstract decimal CalculateTotalPrice();

        public override string ToString()
        {
            return $"{Name}, ціна: {Price} грн";
        }
    }

   

    public class Book : Product
    {
        public int Pages { get; set; }

        public Book(string name, decimal price, int pages)
            : base(name, price)
        {
            Pages = pages;
        }

        public override decimal CalculateTotalPrice()
        {
            return Price + Pages * 0.01m; 
        }

        public override string ToString()
        {
            return base.ToString() + $" (книга, {Pages} сторінок)";
        }
    }

    

    public class Electronics : Product
    {
        public int MemoryGB { get; set; }

        public Electronics(string name, decimal price, int memory)
            : base(name, price)
        {
            MemoryGB = memory;
        }

        public override decimal CalculateTotalPrice()
        {
            return Price + MemoryGB * 5; 
        }

        public override string ToString()
        {
            return base.ToString() + $" (електроніка, {MemoryGB} GB)";
        }
    }

    
    public class Clothing : Product
    {
        public string Size { get; set; }

        public Clothing(string name, decimal price, string size)
            : base(name, price)
        {
            Size = size;
        }

        public override decimal CalculateTotalPrice()
        {
            return Price; 
        }

        public override string ToString()
        {
            return base.ToString() + $" (одяг, розмір {Size})";
        }
    }

    

    public class ProductCatalog<T> where T : IProduct
    {
        private List<T> products = new List<T>();

        public void AddProduct(T product)
        {
            products.Add(product);
        }

        public IEnumerable<T> GetAll()
        {
            return products;
        }
    }

 

    public class Order
    {
        public int OrderNumber { get; set; }
        public List<Product> Items { get; set; } = new List<Product>();

        public decimal TotalPrice { get; set; }

        public delegate void StatusChangedHandler(string message);
        public StatusChangedHandler OnStatusChanged;
    }

    

    public class OrderProcessor
    {
        public void ProcessOrder(Order order)
        {
            decimal sum = 0;

            foreach (var item in order.Items)
            {
                sum += item.CalculateTotalPrice();
            }

            order.TotalPrice = sum;

            // Після обробки викликаємо делегат
            order.OnStatusChanged?.Invoke(
                $"Замовлення №{order.OrderNumber} оброблено. Сума: {order.TotalPrice} грн"
            );
        }
    }

    

    public class NotificationService
    {
        public void SendNotification(string message)
        {
            Console.WriteLine("\n📢 Сповіщення: " + message);
        }
    }

    

    class Program
    {
        static void Main()
        {
            try
            {
                var catalog = new ProductCatalog<Product>();

                catalog.AddProduct(new Book("Гаррі Поттер", 300, 450));
                catalog.AddProduct(new Electronics("Смартфон", 12000, 128));
                catalog.AddProduct(new Clothing("Куртка", 1500, "L"));

                Console.WriteLine("📦 Каталог товарів:");
                foreach (var item in catalog.GetAll())
                    Console.WriteLine(item);

                var order = new Order()
                {
                    OrderNumber = 1,
                    Items = new List<Product>()
                {
                    new Book("Гаррі Поттер", 300, 450),
                    new Electronics("Смартфон", 12000, 128)
                }
                };

                var notification = new NotificationService();
                order.OnStatusChanged = notification.SendNotification;

                var processor = new OrderProcessor();
                processor.ProcessOrder(order);

            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Помилка: " + ex.Message);
            }
        }
    }

}
