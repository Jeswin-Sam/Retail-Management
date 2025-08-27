using ConsoleApp.Services;

namespace ConsoleApp.ConsoleUI
{
    internal class EnhancedUI
    {
        public static void Run()
        {
            ProductService productService = new ProductService();
            SaleService saleService = new SaleService();
            ProductsFileHandler productsFileHandler = new ProductsFileHandler();
            SalesFileHandler salesFileHandler = new SalesFileHandler();

            Basic.clearScrn();
            Title.show();

            while (true)
            {
                Basic.clearScrn();
                Title.show();
                Basic.MainMenu();

                int userInput;
                bool correctInput = Basic.askInput(out userInput);

                if (!correctInput)
                {
                    Basic.warningTextwithClear("Input Should be a Digit");

                    Borders.SingleLineBorder();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("Press any key to continue...");
                    Console.ResetColor();
                    Console.ReadKey();

                    continue;
                }

                if (userInput < 0 || userInput > 9)
                {
                    Basic.warningTextwithClear("Select a Valid Choice (0-9)");

                    Borders.SingleLineBorder();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("Press any key to continue...");
                    Console.ResetColor();
                    Console.ReadKey();

                    continue;
                }

                Basic.clearScrn();
                Title.show();

                switch (userInput)
                {
                    case 1:
                        Basic.heading("ADD NEW PRODUCT");
                        productService.AddNewProduct();
                        break;

                    case 2:
                        Basic.heading("VIEW PRODUCTS");
                        productService.PrintAllProducts();
                        break;

                    case 3:
                        Basic.heading("UPDATE PRODUCT");
                        productService.UpdateProduct();
                        break;

                    case 4:
                        Basic.heading("DELETE PRODUCT");
                        productService.DeleteProduct();
                        break;

                    case 5:
                        Basic.heading("RESTOCK PRODUCT");
                        productService.AddStock();
                        break;

                    case 6:
                        Basic.heading("PROCESS A SALE");
                        saleService.ProcessSale();
                        break;

                    case 7:
                        Basic.heading("SALES REPORT");
                        ShowReportMenu(saleService);
                        
                        //To remove extra from Sales report back
                        userInput = 0;

                        break;

                    case 8:
                        Basic.heading("SAVE TO FILE STORAGE");
                        productsFileHandler.SaveProductsToFile();
                        salesFileHandler.SaveSalesToFile();
                        break;

                    case 9:
                        Basic.heading("LOAD FROM FILE STORAGE");
                        productsFileHandler.LoadProductsFromFile();
                        salesFileHandler.LoadSalesFromFile();
                        break;

                    case 0:
                        Basic.clearScrn();
                        Title.show();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Exiting...");
                        Console.ResetColor();
                        return;

                    default:
                        Basic.warningText("Invalid choice. Try again.");
                        break;
                }

                if (userInput != 0)
                {
                    Borders.SingleLineBorder();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("Press any key to continue...");
                    Console.ResetColor();
                    Console.ReadKey();
                }
            }
        }

        private static void ShowReportMenu(SaleService saleService)
        {
            while (true)
            {
                Basic.clearScrn();
                Title.show();
                Basic.heading("REPORTS MENU");

                Console.WriteLine("[1] View Sales History");
                Console.WriteLine("[2] Sales Report by Product");
                Console.WriteLine("[0] Back to Main Menu");

                int choice;
                bool correctInput = Basic.askInput(out choice);

                if (!correctInput)
                {
                    Basic.warningText("Input Should be a Digit");
                    Console.ReadKey();
                    continue;
                }

                Basic.clearScrn();
                Title.show();

                switch (choice)
                {
                    case 1:
                        Basic.heading("SALES HISTORY");
                        saleService.PrintAllSales();
                        break;

                    case 2:
                        Basic.heading("SALES REPORT BY PRODUCT");
                        saleService.SalesReport();
                        break;

                    case 0:
                        return;

                    default:
                        Basic.warningText("Invalid choice. Try again.");
                        break;
                }

                if (choice != 0)
                {
                    Borders.SingleLineBorder();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("Press any key to continue...");
                    Console.ResetColor();
                    Console.ReadKey();
                }
            }
        }
    }
}
