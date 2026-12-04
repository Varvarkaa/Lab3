using Lab3.AbstractFactory;
using Lab3.Builder;
using Lab3.FactoryMethod;
using Lab3.Singleton;
using System;

namespace Lab3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1. SINGLETON");
            var settings1 = GameSettings.GetInstance();
            settings1.Volume = 80;
            settings1.Language = "Русский";

            var settings2 = GameSettings.GetInstance();
            Console.WriteLine($"Громкость: {settings2.Volume}, Язык: {settings2.Language}");
            Console.WriteLine($"Это один и тот же объект? {ReferenceEquals(settings1, settings2)}");

            Console.WriteLine("\n2. FACTORY METHOD");
            Restaurant pastaRestaurant = new PastaRestaurant();
            pastaRestaurant.OrderDish();

            Restaurant sushiRestaurant = new SushiRestaurant();
            sushiRestaurant.OrderDish();

            Console.WriteLine("\n3. ABSTRACT FACTORY");
            var basicStore = new ClothingStore(new BasicClothingFactory());
            basicStore.ShowOutfit();

            var pickMeStore = new ClothingStore(new PickMeClothingFactory());
            pickMeStore.ShowOutfit();

            Console.WriteLine("\n4. BUILDER");
            var chocolateDirector = new CakeDirector(new ChocolateCakeBuilder());
            chocolateDirector.ConstructCake();
            Console.WriteLine(chocolateDirector.GetCake());

            var fruitDirector = new CakeDirector(new FruitCakeBuilder());
            fruitDirector.ConstructCake();
            Console.WriteLine(fruitDirector.GetCake());
        }
    }
}