using ConsoleApp.ConsoleUI;
using ConsoleApp.Database;
using ConsoleApp.Models;

namespace ConsoleApp
{
    internal class Program
    {

        static void Main(string[] args)
        {


            Basic.clearScrn();
            Title.show();



            do
            {

                Basic.StorageMenu();

                //Console.Write("\nEnter Input: ");
                //bool correctInput = int.TryParse(Console.ReadLine(), out int storageChoice);


                int storageChoice;
                bool correctInput = Basic.askInput(out storageChoice);


                if (!correctInput)
                {

                    Basic.warningTextwithClear("Input should be a digit");
                    continue;

                }

                if(storageChoice<1 || storageChoice > 3)
                {

                    Basic.warningTextwithClear("Select a valid choice");
                    continue;


                }

                if (storageChoice == 1)
                {
                    StorageChoice.choice = 1;
                    break;
                }
                
                if(storageChoice == 2)
                {
                    StorageChoice.choice = 2;
                    break;
                }


                if(storageChoice == 3)
                {
                    Console.WriteLine("\nExiting...");
                    return;
                }
                


            } while (true);











            Basic.clearScrn();
            Title.show();

            do
            {

                int userInput;
                bool correctInput = Basic.askInput(out userInput);

                if (!correctInput)
                {

 
                    Basic.warningTextwithClear("Input should be a digit");
                    continue;

                }

                if(userInput == 6)
                {
                    Console.WriteLine("\nExiting...");
                    return;
                }





            } while (true);


            


        }
    }
}
