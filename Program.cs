namespace GNET71_ADVANCED02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Laptop",
                    Category = "Electronics",
                    Price = 1200,
                    Stock = 10
                },

                new Product
                {
                    Id = 2,
                    Name = "Phone",
                    Category = "Electronics",
                    Price = 800,
                    Stock = 25
                },

                new Product
                {
                    Id = 3,
                    Name = "T-Shirt",
                    Category = "Clothing",
                    Price = 30,
                    Stock = 100
                },

                new Product
                {
                    Id = 4,
                    Name = "Jeans",
                    Category = "Clothing",
                    Price = 60,
                    Stock = 50
                },

                new Product
                {
                    Id = 5,
                    Name = "Chocolate",
                    Category = "Food",
                    Price = 5,
                    Stock = 200
                },

                new Product
                {
                    Id = 6,
                    Name = "C# Book",
                    Category = "Books",
                    Price = 45,
                    Stock = 30
                },

                new Product
                {
                    Id = 7,
                    Name = "Headphones",
                    Category = "Electronics",
                    Price = 150,
                    Stock = 15
                }
            };
            Console.WriteLine("===== Smart Product Search =====");
            List<Product> electronics = SearchProducts(catalog, p => p.Category == "Electronics");
            PrintProducts(electronics);
            Console.WriteLine();
            List<Product> cheapProducts = SearchProducts(catalog, p => p.Price < 50);
            Console.WriteLine("===== Products Under $50 =====");
            PrintProducts(cheapProducts);
            Console.WriteLine();
            List<Product> inStock = SearchProducts(catalog, p => p.Stock > 0);
            Console.WriteLine("===== Available Products =====");
            PrintProducts(inStock);
            Console.WriteLine();
            Console.WriteLine("===== Reports =====");
            PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));
            Console.WriteLine();
            PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
            Console.WriteLine();
            Console.WriteLine("===== Transform Products =====");
            List<string> summaries = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            foreach (string summary in summaries)
            {
                Console.WriteLine(summary);
            }
            Console.WriteLine();
            Console.WriteLine("===== Price Labels =====");
            List<string> labels =
                TransformProducts(
                    catalog,
                    p =>
                    p.Price > 100
                    ? $"{p.Name}: Expensive!"
                    : $"{p.Name}: Affordable"
                );
            foreach (string label in labels)
            {
                Console.WriteLine(label);
            }
            Console.WriteLine();
            Console.WriteLine("===== Low Stock Alert =====");
            List<Product> lowStock =
                FilterProducts(
                    catalog,
                    p => p.Stock < 20
                );
            foreach (Product product in lowStock)
            {
                Console.WriteLine(
                    $"[LOW STOCK] {product.Name}: only {product.Stock} left!"
                );
            }
        }
        static List<Product> SearchProducts(
            List<Product> products,
            Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (filter(product))
                {
                    result.Add(product);
                }
            }
            return result;
        }
        static void PrintReport(
            List<Product> products,
            Action<Product> action)
        {
            foreach (Product product in products)
            {
                action(product);
            }
        }
        static List<string> TransformProducts(
            List<Product> products,
            Func<Product, string> transformer)
        {
            List<string> result = new List<string>();

            foreach (Product product in products)
            {
                result.Add(
                    transformer(product)
                );
            }
            return result;
        }
        static List<Product> FilterProducts(
            List<Product> products,
            Predicate<Product> condition)
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (condition(product))
                {
                    result.Add(product);
                }
            }
            return result;
        }
        static void PrintProducts(
            List<Product> products)
        {
            foreach (Product product in products)
            {
                Console.WriteLine(
                    $"{product.Name} - ${product.Price} - Stock: {product.Stock}"
                );
            }
        }
    }



    class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public double Price { get; set; }
        public int Stock { get; set; }
    }
}