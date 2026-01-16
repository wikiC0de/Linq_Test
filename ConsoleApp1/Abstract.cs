using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public abstract class Animal
    {
        public abstract void makeSound();

        public virtual void sleep() {
            Console.WriteLine("Animal Sleeping");
        }
    }

    public class dog : Animal
    {
        public override void makeSound()
        {
            Console.WriteLine("Dog Make Soung");
        }

        public override void sleep() {
            Console.WriteLine("Dog Is Sleeping !!!!!");
        }
    }
}
