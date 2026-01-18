using AnyMals_1.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnyMals_1.Classes
{
    internal class Animal : IVoice
    {
        protected string sound;

        public virtual void Say()
        {
            Console.WriteLine(sound);
        }

        public void Go()
        {
            Console.WriteLine("Step, step, step");
        }
    }
}
