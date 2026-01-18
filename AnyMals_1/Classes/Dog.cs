using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnyMals_1.Classes
{
    internal class Dog : Animal
    {
        public Dog()
        {
            sound = "Woof";
        }

        public override void Say()
        {
            Console.Write("Dog says: ");
            base.Say();
        }
    }
}
