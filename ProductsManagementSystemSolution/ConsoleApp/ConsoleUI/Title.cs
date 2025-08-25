
namespace ConsoleApp.ConsoleUI
{
    internal class Title
    {
       
        public static void show()
        {
 
            Console.WriteLine("----------------------------------------------------------------------------------------------------------------------\n");
            string title = "PRODUCT MANAGEMENT SYSTEM";
            int x = (Console.WindowWidth - title.Length) / 2;

            Console.SetCursorPosition(x, 1);
            Console.WriteLine(title);
            Console.WriteLine("----------------------------------------------------------------------------------------------------------------------\n");


        }


    }
}
