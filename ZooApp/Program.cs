// See https://aka.ms/new-console-template for more information
using ZooLib.model;

Console.WriteLine("Hello, World!");

Animal kat = new Animal("Trøffel", "Female");
Panda panda = new Panda("Pooh", "Male");
Tiger tiger = new Tiger("Shere Khan", "Male");

Console.WriteLine(kat);
Console.WriteLine(panda);
Console.WriteLine(tiger);

Console.WriteLine("=== hvad spiser de ===");
Console.WriteLine(kat.Eat());
Console.WriteLine(panda.Eat());
Console.WriteLine(tiger.Eat());


IZooAnimals zoo = new ZooAnimalsFiles();
zoo.Name = "Copenhagen Zoo";
Console.WriteLine(zoo);

zoo.Add(kat);
zoo.Add(panda);
zoo.Add(tiger);
zoo.Add(new Panda("Poohaa", "Female"));
zoo.Add(new Tiger("Tigger", "Female"));

List<Animal> animals = zoo.ListAll();
foreach (Animal animal in animals)
{
    Console.WriteLine(animal.Eat());
}