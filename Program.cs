// See https://aka.ms/new-console-template for more information
using Interface;
using System.Security.Cryptography;

Console.WriteLine("Hello, World!");
IAnimal a = new Dog();
IAnimal a1 = new Cat();
IAnimal a2 = new Dog();
IAnimal a3 = new Dog();
IAnimal a4 = new Cat();
a.MakeSound();
a1.MakeSound();


Console.WriteLine("----loop animals----");
List<IAnimal> animals = new List<IAnimal>();
animals.Add(a);
animals.Add(a1);    
animals.Add(a2);
animals.Add(a3);
animals.Add(a4);
foreach (IAnimal i in animals)
{
    i.MakeSound();
}

Console.WriteLine("----where do you live----");
List<IAnimal> animals1 = new List<IAnimal>();
animals1.Add(a);
animals1.Add(a1);
animals1.Add(a2);
animals1.Add(a3);
animals1.Add(a4);

foreach (IAnimal i in animals1)
{
   i.GetDetails();
}


