using System;
using System.Collections.Generic;

namespace EjemploPolimorfismo
{
    // Clase base con método virtual
    public class Animal
    {
        public string Nombre { get; set; }

        public virtual void HacerSonido()
        {
            Console.WriteLine("El animal hace un sonido indistinto.");
        }
    }

    // Clases derivadas que sobrescriben el método
    public class Perro : Animal
    {
        public override void HacerSonido()
        {
            Console.WriteLine($"{Nombre} hace: ¡Guau!");
        }
    }

    public class Gato : Animal
    {
        public override void HacerSonido()
        {
            Console.WriteLine($"{Nombre} hace: ¡Miau!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Animal> lista = new List<Animal>
            {
                new Perro { Nombre = "Firulais" },
                new Gato  { Nombre = "Michi" }
            };

            // Aunque la lista es de tipo Animal, se ejecuta el método override de cada tipo
            foreach (var a in lista)
            {
                a.HacerSonido();
            }

            Console.WriteLine("Presiona una tecla para salir...");
            Console.ReadKey();
        }
    }
}
