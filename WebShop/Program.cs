using WebShop.ProductData;

namespace WebShop
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Product> inventory = new List<Product>
            {
                new Book {Name = "Bilbo", Brand = "brr", Author = "jkk", Price= 1232.99},
                new Clothing {Name = "T-shirt", Brand = "Hm", Price = 1992.99, Size = "M"},
                new Electronics { Name = "Pc", Brand= "samsung", Price = 2111.99, WarrantyYears = 3}
            };

            bool running = true;

            while (running)
            {
                Console.WriteLine("==== Tamins WebShop Admin Panel ====");
                Console.WriteLine("[1]. Add product");
                Console.WriteLine("[2]. Product List");
                Console.WriteLine("[3]. Total amount of products ");
                Console.WriteLine("[4]. Total amount $");
                Console.WriteLine("[5]. Change global discount ");
                Console.WriteLine("[6]. Quit ");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Clear();
                        AddProuduct(inventory);
                        break;
                    case 2:
                        ListProducts(inventory);
                        break;
                    case 3:
                        Console.WriteLine($"Total of products: {Product.TotalCount}");
                        break;
                    case 4:
                        Console.WriteLine($"The total value of your inventory is {CalculateValue(inventory)}");
                        break;
                    case 5:
                        ChangeDiscount();
                        Console.WriteLine("The discount is now added to all the products");
                        break;
                    case 6:
                        Console.WriteLine("Quiting program");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }

            static void AddProuduct(List<Product> inventory)
            {
                Console.WriteLine("[1]. Book");
                Console.WriteLine("[2]. Electronics");
                Console.WriteLine("[3]. Ckothing");

                Console.WriteLine("Choose: ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Book b = new Book();
                        FillCommonFields(b);
                        Console.Write("Author: ");
                        b.Author = Console.ReadLine();
                        inventory.Add(b);
                        break;
                    case 2:
                        Electronics e = new Electronics();
                        FillCommonFields(e);
                        Console.Write("Warranty (years): ");
                        e.WarrantyYears = int.Parse(Console.ReadLine());
                        inventory.Add(e);
                        break;
                    case 3:
                        Clothing c = new Clothing();
                        FillCommonFields(c);
                        Console.Write("Size: ");
                        c.Size = Console.ReadLine();
                        inventory.Add(c);
                        break;
                    default:
                        break;

                }
            }

            static void FillCommonFields(Product p)
            {
                Console.Write("Name: ");
                p.Name = Console.ReadLine();

                Console.Write("Brand: ");
                p.Brand = Console.ReadLine();

                Console.Write("Price: ");
                p.Price = double.Parse(Console.ReadLine());

            }

            static void ListProducts(List<Product> products)
            {
                foreach (Product p in products)
                {
                    Console.WriteLine(p.ProductDetails());
                }
            }

            static double CalculateValue(List<Product> products)
            {

                double sum = 0;

                foreach (Product p in products)
                {
                    sum += p.Price;

                }

                return sum;
            }

            static void ChangeDiscount()
            {
                Console.Write("New discount in %: ");
                double procent = double.Parse(Console.ReadLine());
                Product.SetGlobalDiscount(procent);
            }

        }


    }
}
