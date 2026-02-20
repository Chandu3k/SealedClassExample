using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SealedClassExample
{
    internal sealed class ChildData: BaseData
    {
        public  void DisplayStudentData()
        {
            Console.WriteLine("I am a student data");
        }

    }
}
