//For Exceptions
using ConsoleApp.Exceptions;


namespace ConsoleApp.Utilities
{
    public static class Validator
    {

        public static void NameCheck(string name)
        {

            if (name == "")
            {
                throw new ProductUpdateException("Name cannot be empty");
            }

            if (name.Trim().Length == 0)
            {
                throw new ProductUpdateException("Name cannot be 'space'");
            }

            if (!char.IsLetterOrDigit(name.Trim()[0]))
            {
                throw new ProductUpdateException("Name must start with a letter or number");
            }

        }


        // Add validation method for quantity check and price check (just like above method)


    }
}
