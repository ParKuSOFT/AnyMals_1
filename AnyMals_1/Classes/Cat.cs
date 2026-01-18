using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnyMals_1.Classes
{
    internal class Cat : Animal
    {
        public Cat()
        {
            sound = "Meow";
        }

        public override void Say()
        {
            Console.Write("Cat says: ");
            base.Say();
        }
    }
}
