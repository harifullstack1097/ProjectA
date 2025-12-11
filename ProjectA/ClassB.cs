using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectA
{
    class ClassB : classA
    {

        public void display()
        {
            Console.WriteLine("hi");
           // Console.WriteLine();
            classA a = new classA();
           
            a.show();
        }
        static void Main()
        {
            ClassB b= new ClassB();
            b.display();

        }

    }
}
