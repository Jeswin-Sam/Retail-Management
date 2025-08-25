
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
            Console.WriteLine(text+"\n");

            Console.ResetColor();

        }

        public static void warningTextwithClear(string text)
        {
            Basic.clearScrn();
            Title.show();
            Basic.warningText(text);

        }


        public static void StorageMenu()
        {

            heading("SELECT STORAGE");

            Console.WriteLine("[1] FileStorage");
            Console.WriteLine("[2] MySQL");
            Console.WriteLine("[3] Exit");

        }

        public static void heading(string text) {

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("===== " + text + " =====\n");
            Console.ResetColor();

        }
        

        public static bool askInput(out int userInput)
        {

            Console.Write("\nEnter Input: ");
            bool correctInput = int.TryParse(Console.ReadLine(), out userInput);
            return correctInput;

        }


    }
}
