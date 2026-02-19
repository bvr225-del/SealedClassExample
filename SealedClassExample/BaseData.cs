using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SealedClassExample
{
    //To make a class as sealed we must use key word Sealed before classname.
    //It is mainly used to avoid inheritance
    internal sealed class BaseData
    {
        public void DisplayData()
        {
            Console.WriteLine("I am DisplayData");
        }
    }
}
