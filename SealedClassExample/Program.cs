using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SealedClassExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ChildData obj = new ChildData();
            obj.DisplayData();//we used sealed class as parent,due to tat we are not able to access here
            obj.DisplayStudentData();//selaed class restrict the inheritence process.
            Console.ReadLine();
        }
    }
}
