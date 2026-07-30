using System;
using System.Collections.Generic;

namespace ExerciciosPo
{
    public interface IFormaGeometrica
    {
        double CalcularArea();
        double CalcularPerimetro();
    }

    public class Retangulo : IFormaGeometrica
    {
        public double Largura { get; set; }
        public double Altura { get; set; }

        public Retangulo(double largura, double altura)
        {
            Largura = largura;
            Altura = altura;
        }

        public double CalcularArea() => Largura * Altura;
        public double CalcularPerimetro() => 2 * (Largura + Altura);
    }

    public class Circulo : IFormaGeometrica
    {
        public double Raio { get; set; }

        public Circulo(double raio) => Raio = raio;

        public double CalcularArea() => Math.PI * Raio * Raio;
        public double CalcularPerimetro() => 2 * Math.PI * Raio;
    }

    public class Triangulo : IFormaGeometrica
    {
        public double LadoA { get; set; }
        public double LadoB { get; set; }
        public double LadoC { get; set; }

        public Triangulo(double ladoA, double ladoB, double ladoC)
        {
            LadoA = ladoA;
            LadoB = ladoB;
            LadoC = ladoC;
        }

        public double CalcularPerimetro() => LadoA + LadoB + LadoC;

        public double CalcularArea()
        {
            double s = CalcularPerimetro() / 2; // semiperimetro
            return Math.Sqrt(s * (s - LadoA) * (s - LadoB) * (s - LadoC));
        }
    }

    public static class Exercicio02
    {
        public static void Executar()
        {
            List<IFormaGeometrica> formas = new List<IFormaGeometrica>
            {
                new Retangulo(4, 6),
                new Circulo(3),
                new Triangulo(3, 4, 5)
            };

            foreach (IFormaGeometrica forma in formas)
            {
                Console.WriteLine(forma.GetType().Name);
                Console.WriteLine("  Area......: " + forma.CalcularArea().ToString("F2"));
                Console.WriteLine("  Perimetro.: " + forma.CalcularPerimetro().ToString("F2"));
                Console.WriteLine();
            }
        }
    }
}