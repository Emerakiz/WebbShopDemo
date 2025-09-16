using System.Runtime.InteropServices;
using WebbShop.ProductData;

namespace WebbShop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> inventory = new List<Product>()
            {
                new Book {Name = "Shadow", Brand = "Bokhandlaren", Price = 99.99, Author = "Remus"},
                new Clothing {Name = "Top", Brand = "HM", Price = 49.99, Size = "M"},
                new Electronics {Name = "Mobil", Brand = "IOS", Price = 89.99, WarrantyYears = 3}
            };

            bool running = true;
            while (running)
            {
                
                Console.WriteLine("== Webshop Admin Panel🦄 ===");
                Console.WriteLine("[1] Lägg till Produkt");
                Console.WriteLine("[2] Lista Produkter");
                Console.WriteLine("[3] Lager Saldo");
                Console.WriteLine("[4] Totalt värde");
                Console.WriteLine("[5] Ändra global rabatt");
                Console.WriteLine("[6] Avsluta");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddProductMenu(inventory);
                        break;
                    case 2:
                        ListProducts(inventory);
                        break;
                    case 3:
                        Console.WriteLine($"Saldo: {Product.TotalCount}");
                        
                        break;
                    case 4:
                        Console.WriteLine($"Saldo: {CalculateTotalValue(inventory)}");
                        
                        break;
                    case 5:
                        ChangeGlobalDiscount();
                        Console.WriteLine("Discount now added to products");
                        break;
                    case 6:
                        Console.WriteLine("Exit");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Fel input... Tryck en knapp för att fortsätta..");
                        Console.ReadKey();
                        break;
                }


            }

            static void AddProductMenu(List<Product> inventory)
            {
                Console.WriteLine("[1] Book");
                Console.WriteLine("[2] Electronics");
                Console.WriteLine("[3] Clothing");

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
                        Console.Write("Warranty years: ");
                        e.WarrantyYears = int.Parse(Console.ReadLine());
                        break;
                    case 3:
                        Clothing c = new Clothing();
                        FillCommonFields(c);
                        Console.Write("Size: ");
                        c.Size = Console.ReadLine();
                        break;
                    default:
                        Console.WriteLine("Fel input... Tryck en knapp för att fortsätta...");
                        Console.ReadKey();
                        break;
                }
            }
            static void FillCommonFields(Product p)
            {
                Console.Write("Namn: ");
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
                    Console.WriteLine("Tryck en knapp för att fortsätta..");
                    Console.ReadKey();
                }
            }

            static double CalculateTotalValue(List<Product> products)
            {
                double sum = 0;
                foreach (Product p in products)
                {
                    sum += p.Price;
                }

                return sum;

            }

            static void ChangeGlobalDiscount()
            {
                Console.Write("New discount in %: ");
                double percent = double.Parse(Console.ReadLine());
                Product.SetGlobaldiscountPercent(percent);
            }
        }


        
    }
}
