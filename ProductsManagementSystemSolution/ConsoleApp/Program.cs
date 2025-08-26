using ConsoleApp.ConsoleUI;
using ConsoleApp.Database;
using ConsoleApp.Utilities;

namespace ConsoleApp
{
    internal class Program
    {

        static void Main(string[] args)
        {

            DatabaseInitializer.Initialize();
            EnhancedUI.Run();

            //SamUi.run();


            /*  Removed idea for selecting storage at start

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

                    Basic.warningTextwithClear("Input Should be a Digit");
                    continue;

                }

                if (storageChoice < 1 || storageChoice > 3)
                {

                    Basic.warningTextwithClear("Select a Valid Choice");
                    continue;


                }

                if (storageChoice == 1)
                {
                    StorageChoice.choice = 1;
                    break;
                }

                if (storageChoice == 2)
                {
                    StorageChoice.choice = 2;
                    break;
                }


                if (storageChoice == 3)
                {
                    Console.WriteLine("\nExiting...");
                    return;
                }



            } while (true);

            */









            //Basic.clearScrn();
            //Title.show();

            //do
            //{

            //    Basic.MainMenu();


            //    int userInput;
            //    bool correctInput = Basic.askInput(out userInput);

            //    if (!correctInput)
            //    {


            //        Basic.warningTextwithClear("Input Should be a Digit");
            //        continue;

            //    }


            //    if (userInput < 1 || userInput > 8)
            //    {

            //        Basic.warningTextwithClear("Select a Valid Choice");
            //        continue;


            //    }

            //    if (userInput == 8)
            //    {
            //        Console.WriteLine("\nExiting...");
            //        return;
            //    }





            //} while (true);





        }
    }
}
