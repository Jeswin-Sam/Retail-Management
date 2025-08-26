namespace ConsoleApp.ConsoleUI
{
    internal class Basic
    {
        public static void clearScrn()
        {
            Console.Clear();
        }

        public static void warningText(string text)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(text + "\n");
            Console.ResetColor();
        }

        public static void warningTextwithClear(string text)
        {
            Basic.clearScrn();
            Title.show();
            Basic.warningText(text);
        }

        public static void successText(string text)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(text + "\n");
            Console.ResetColor();
        }

        public static void infoText(string text)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        public static void StorageMenu()
        {
            heading("SELECT STORAGE");
            Console.WriteLine("[1] FileStorage");
            Console.WriteLine("[2] MySQL");
            Console.WriteLine("[3] Exit");
        }

        public static void MainMenu()
        {
            heading("MAIN MENU");
            Console.WriteLine("[1] Add New Product");
            Console.WriteLine("[2] View Products");
            Console.WriteLine("[3] Update a Product");
            Console.WriteLine("[4] Delete a Product");
            Console.WriteLine("[5] Restock Product");
            Console.WriteLine("[6] Process a SALE");
            Console.WriteLine("[7] View Report");
            Console.WriteLine("[8] Save to FileStorage");
            Console.WriteLine("[9] Load from FileStorage");
            Console.WriteLine("[0] Exit");
        }

        public static void heading(string text)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("===== " + text + " =====\n");
            Console.ResetColor();
        }

        public static bool askInput(out int userInput)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\nEnter Input: ");
            Console.ResetColor();
            bool correctInput = int.TryParse(Console.ReadLine(), out userInput);
            return correctInput;
        }

        public static string askStringInput(string prompt)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(prompt + ": ");
            Console.ResetColor();
            return Console.ReadLine();
        }

        public static decimal askDecimalInput(string prompt)
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write(prompt + ": ");
                Console.ResetColor();

                if (decimal.TryParse(Console.ReadLine(), out decimal result))
                {
                    return result;
                }
                warningText("Please enter a valid decimal number.");
            }
        }

        public static int askIntInput(string prompt)
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write(prompt + ": ");
                Console.ResetColor();

                if (int.TryParse(Console.ReadLine(), out int result))
                {
                    return result;
                }
                warningText("Please enter a valid number.");
            }
        }

        public static DateTime askDateInput(string prompt)
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write(prompt + " (yyyy-mm-dd): ");
                Console.ResetColor();

                if (DateTime.TryParse(Console.ReadLine(), out DateTime result))
                {
                    return result;
                }
                warningText("Please enter a valid date in yyyy-mm-dd format.");
            }
        }
    }
}