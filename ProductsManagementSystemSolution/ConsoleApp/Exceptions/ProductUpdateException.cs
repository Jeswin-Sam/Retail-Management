using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.Exceptions
{
    public class ProductUpdateException:Exception
    {
        public ProductUpdateException(string? message) : base(message)
        {
        }

        public ProductUpdateException(string message, Exception ex) : base(message)
        {

        }


    }
}
