using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SealedClassExample
{
    //sealed class is restrict the inheritence process .
    internal class ChildData:BaseData
    {
        public void DisplayStudentData()
        {
            Console.WriteLine("I am display student data");
        }
    }
}
