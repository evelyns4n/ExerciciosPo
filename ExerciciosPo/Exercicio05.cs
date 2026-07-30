using System;
using System.Collections.Generic;

namespace ExerciciosPo
{
    public interface ITransporte
    {
        void IniciarViagem(string destino);
        void FinalizarViagem();
    }

    public class Carro : ITransporte
    {
        public void IniciarViagem(string destino)
            => Console.WriteLine("Carro: saindo pela estrada rumo a " + destino + ".");

        public void FinalizarViagem()
            => Console.WriteLine("Carro: chegou ao destino e estacionou.");
    }

    public class Aviao : ITransporte
    {
        public void IniciarViagem(string destino)
            => Console.WriteLine("Aviao: decolando com destino a " + destino + ".");

        public void FinalizarViagem()
            => Console.WriteLine("Aviao: pousou e taxiou ate o portao.");
    }

    public class Trem : ITransporte
    {
        public void IniciarViagem(string destino)
            => Console.WriteLine("Trem: partindo da estacao em direcao a " + destino + ".");

        public void FinalizarViagem()
            => Console.WriteLine("Trem: chegou a estacao final.");
    }

    public static class Exercicio05
    {
        public static void Executar()
        {
            List<ITransporte> transportes = new List<ITransporte>
            {
                new Carro(),
                new Aviao(),
                new Trem()
            };

            foreach (ITransporte transporte in transportes)
            {
                transporte.IniciarViagem("Blumenau");
                transporte.FinalizarViagem();
                Console.WriteLine();
            }
        }
    }
}