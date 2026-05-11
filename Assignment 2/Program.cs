namespace Assignment_2
{
    internal class Program
    {
       
        private static bool IsElectronics(Product p)
        {
            return p.Category == "Electronics";
        }

        private static bool IsUnderFifty(Product p)
        {
            return p.Price < 50;
        }

      
        private static bool IsInStock(Product p)
        {
            return p.Stock > 0;
        }

        private static bool IsClothingUnderHundred(Product p)
        {
            return p.Category == "Clothing" && p.Price < 100;
        }

       
        private static bool IsLowStock(Product p)
        {
            return p.Stock < 20;
        }

      
        private static void PrintShortReport(Product p)
        {
            Console.WriteLine($"{p.Name} - ${p.Price}");
        }

     
        private static void PrintDetailedReport(Product p)
        {
            Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}");
        }

      
        private static string CreateSummary(Product p)
        {
            return $"{p.Name} (${p.Price})";
        }

    
        private static string CreatePriceLabel(Product p)
        {
            return $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}";
        }

        
        static void Main(string[] args)
        {
            var catalog = ProductCatalog.GetCatalog();
            var generator = new ReportGenerator();

            // =================================================================
            // Task 01 : Smart Product Search (Func Delegate)
            // =================================================================
         

            Console.WriteLine("=== Task 01 : Smart Product Search ===\n");

            Console.WriteLine("--- Electronics ---");
            var electronics = generator.SearchItems(catalog, IsElectronics);
            foreach (var p in electronics) Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            Console.WriteLine("\n--- Under $50 ---");
            var under50 = generator.SearchItems(catalog, IsUnderFifty);
            foreach (var p in under50) Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            Console.WriteLine("\n--- In Stock ---");
            var inStock = generator.SearchItems(catalog, IsInStock);
            foreach (var p in inStock) Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            Console.WriteLine("\n--- Clothing Under $100 ---");
            var clothingUnder100 = generator.SearchItems(catalog, IsClothingUnderHundred);
            foreach (var p in clothingUnder100) Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");


            // =================================================================
            // Task 03 : Custom Report Generator
            // =================================================================
            Console.WriteLine("\n\n=== Task 03 : Custom Report Generator ===\n");

            // ================================================================
            // 3.1 Print Reports (Action Delegate)
            // ================================================================
         

            Console.WriteLine("--- Short Report ---");
            generator.PrintReport(catalog, PrintShortReport);

            Console.WriteLine("\n--- Detailed Report ---");
            generator.PrintReport(catalog, PrintDetailedReport);

            // ================================================================
            // 3.2 Transform Products (Func Delegate with TSource and TResult)
            // ================================================================
            

            Console.WriteLine("\n--- Summary List ---");
            var summaryList = generator.TransformItems(catalog, CreateSummary);
            foreach (var item in summaryList) Console.WriteLine(item);

            Console.WriteLine("\n--- Price Labels ---");
            var priceLabels = generator.TransformItems(catalog, CreatePriceLabel);
            foreach (var label in priceLabels) Console.WriteLine(label);

            // ================================================================
            // 3.3 Filter Products (Predicate Delegate)
            // ================================================================


            Console.WriteLine("\n--- Low-Stock Alert ---");
            var lowStock = generator.FilterItems(catalog, IsLowStock);
            foreach (var p in lowStock) Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");


            // =================================================================
            // BONUS: ANONYMOUS METHODS DEMONSTRATION
            // =================================================================
      

            Console.WriteLine("\n\n=== BONUS: Anonymous Methods Demo ===\n");

            Console.WriteLine("--- Books Category (Anonymous Method) ---");
            var books = generator.SearchItems(catalog, delegate (Product p) {
                return p.Category == "Books";
            });
            foreach (var p in books) Console.WriteLine($"{p.Name} - ${p.Price}");

            Console.WriteLine("\n--- Custom Format (Anonymous Method) ---");
            generator.PrintReport(catalog, delegate (Product p) {
                Console.WriteLine($">>> {p.Name} belongs to {p.Category}");
            });

            Console.WriteLine("\n--- High Value Items (Anonymous Method) ---");
            var highValue = generator.FilterItems(catalog, delegate (Product p) {
                return p.Price > 500;
            });
            foreach (var p in highValue) Console.WriteLine($"[HIGH VALUE] {p.Name}: ${p.Price}");
        }
    }
}
