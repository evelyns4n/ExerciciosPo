using System;
using System.Collections.Generic;

namespace ExerciciosPo
{
    public interface IAnimal
    {
        void Falar();
        void Mover();
    }

    public class Cachorro : IAnimal
    {
        public void Falar() => Console.WriteLine("Cachorro: Au au!");
        public void Mover() => Console.WriteLine("Cachorro: corre com as quatro patas.");
    }

    public class Gato : IAnimal
    {
        public void Falar() => Console.WriteLine("Gato: Miau!");
        public void Mover() => Console.WriteLine("Gato: anda silenciosamente.");
    }

    public class Passaro : IAnimal
    {
        public void Falar() => Console.WriteLine("Passaro: Piu piu!");
        public void Mover() => Console.WriteLine("Passaro: voa batendo as asas.");
    }

    public static class Exercicio01
    {
        public static void Executar()
        {
            List<IAnimal> animais = new List<IAnimal> { new Cachorro(), new Gato(), new Passaro() };
            foreach (IAnimal animal in animais)
            {
                animal.Falar();
                animal.Mover();
            }
        }
    }
}