using oop_assignment2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace oop_assignment2.Models
{
    internal abstract class Animal
    {
        
        public string Name;
        public Animal(string name)
        {
            Name = name;

        }
        public abstract void MakeSound();

    }
}
class Dog : Animal
{
    public Dog(string name) : base(name) { }
    public override void MakeSound()
    {

        Console.WriteLine($"{Name} says: Woof!");
    }
}
class Cat : Animal
{
    public Cat(string name) : base(name) { }
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} says: Meow!");
    }
}
class Cow : Animal
{
    public Cow(string name) : base(name) { }
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} says: Moo!");
    }
}

