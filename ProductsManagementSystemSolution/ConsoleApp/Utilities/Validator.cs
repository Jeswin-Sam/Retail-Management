//For Exceptions
using ConsoleApp.Exceptions;

namespace ConsoleApp.Utilities
{
    public static class Validator
    {

        public static void NameCheck(string name)
        {

            if (name == null || name.Trim().Length == 0)
            {
                throw new ProductUpdateException("Name cannot be empty or whitespaces");
            }


            if (!char.IsLetterOrDigit(name.Trim()[0]))
            {
                throw new ProductUpdateException("Name must start with a letter or number");
            }

        }
        public static void QuantityCheck(int quantity)
        {

            if (quantity< 0)
            {
                throw new ProductUpdateException("Quantity cannot be negative");
            }


        }
        public static void PriceCheck(float price)
        {
            if (price<0)
            {
                throw new ProductUpdateException("Price cannot be negative");
            }
        }

        public static void DateCheck(DateOnly date)
        { 
            DateOnly today = DateOnly.FromDateTime(DateTime.Now);
            if (date < today)
            {
                throw new PastDateNotAllowedException("Date cannot be less than today");
            }
        }



    }
}
