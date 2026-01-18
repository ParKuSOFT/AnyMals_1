using AnyMals_1.Classes;
using AnyMals_1.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnyMals_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<IVoice> animals = new List<IVoice>
            {
                new Cat(),
                new Dog()
            };

            foreach (var animal in animals)
            {
                animal.Say(); // Полиморфный вызов
            }
        }
    }
}
