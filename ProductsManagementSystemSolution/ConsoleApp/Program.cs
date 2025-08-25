using ConsoleApp.Models;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            Console.WriteLine("Starting...");


            //wrong date time validation needed for Datetime in Electronics

            Product ep = new ElectronicsProduct("laptop",10,2000,new DateOnly(2026,1,12));


            Console.WriteLine(ep);




            Console.WriteLine("End");

        }
    }
}
