using ConsoleApp.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

            if (!char.IsLetter(name.Trim()[0]))
            {
                throw new ProductUpdateException("Name must start with a letter");
            }

        }


        // Add validation method for quantity check and price check (just like above method)


    }
}
