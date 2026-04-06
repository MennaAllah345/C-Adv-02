using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Adv_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region create list of product
            List<Product> catalog = new List<Product>()
        {
            new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
            new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
            new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
            new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
            new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
            new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
            new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
            new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
            new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
            new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
        };
            #endregion

            #region Task 01
            //// 1. Electronics
            //var electronics = SearchProducts(catalog, p => p.Category == "Electronics");

            //// 2. Price < 50
            //var cheapProducts = SearchProducts(catalog, p => p.Price < 50);

            //// 3. In Stock
            //var inStock = SearchProducts(catalog, p => p.Stock > 0);

            //// 4. Clothing < 100
            //var clothingUnder100 = SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);

            #endregion

            #region Task 03:
            ////Scenario 1: Short Report
            //Console.WriteLine("\n--- Short Report ---");

            //PrintReport(catalog, p =>
            //{
            //    Console.WriteLine($"{p.Name} - ${p.Price}");
            //});

            ////Scenario 2: Detailed Report
            //Console.WriteLine("\n--- Detailed Report ---");

            //PrintReport(catalog, p =>
            //{
            //    Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}");
            //});

            ////Scenario 3: Summary List
            //var summary = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");

            //Console.WriteLine("\n--- Summary List ---");
            //foreach (var item in summary)
            //{
            //    Console.WriteLine(item);
            //}


            ////Scenario 4: Price Label
            //var labels = TransformProducts(catalog, p =>
            //      $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");

            //Console.WriteLine("\n--- Price Labels ---");
            //foreach (var item in labels)
            //{
            //    Console.WriteLine(item);
            //}

            ////Scenario 5: Low Stock Alert
            //var lowStock = FilterProducts(catalog, p => p.Stock < 20);

            //Console.WriteLine("\n--- Low Stock Alert ---");

            //foreach (var p in lowStock)
            //{
            //    Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
            //}

            #endregion

        }


        #region Task 01
        //public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        //{
        //    List<Product> result = new List<Product>();

        //    foreach (var product in products)
        //    {
        //        if (filter(product)) // تطبيق الشرط
        //        {
        //            result.Add(product);
        //        }
        //    }

        //    return result;
        //}

        #endregion

        #region Task 03:
        //public static void PrintReport(List<Product> products, Action<Product> printer)
        //{
        //    foreach (var product in products)
        //    {
        //        printer(product);
        //    }
        //}

        //// Func<Product, T> لأننا بنرجع قيمة جديدة
        //public static List<T> TransformProducts<T>(List<Product> products, Func<Product, T> transformer)
        //{
        //    List<T> result = new List<T>();

        //    foreach (var product in products)
        //    {
        //        result.Add(transformer(product));
        //    }

        //    return result;
        //}


        //// Predicate<Product> مخصص للفلترة (بيرجع bool)
        //public static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        //{
        //    List<Product> result = new List<Product>();

        //    foreach (var product in products)
        //    {
        //        if (condition(product))
        //        {
        //            result.Add(product);
        //        }
        //    }

        //    return result;
        //}
        #endregion
    }
}
