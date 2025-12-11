using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectA
{
    public class classA
    {

        public string Name = "Hari";
        private int Age = 20;
        protected string Section = "A";


        public void show() 
        {
            Console.WriteLine(Name);//Acessble
            Console.WriteLine(Age);//Acessble   
            Console.WriteLine(Section);//Acessble   

        }

    }
}
