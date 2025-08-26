using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.Exceptions
{
    public class PastDateNotAllowedException : Exception
    {
        public PastDateNotAllowedException(String message) : base(message)
        {
        }
    }
}
