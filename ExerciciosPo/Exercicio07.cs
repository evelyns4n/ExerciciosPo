using System;
using System.Collections.Generic;

namespace ExerciciosPo
{
    public interface IFretavel
    {
        decimal CalcularFrete(decimal distanciaKm);
    }

    public abstract class Produto : IFretavel
    {
        public string Nome { get; set; }
        public decimal PrecoBase { get; set; }

        public Produto(string nome, decimal precoBase)
        {
            Nome = nome;
            PrecoBase = precoBase;
        }

        public void ExibirResumo()
        {
            Console.WriteLine(Nome + " | preco base: " + PrecoBase.ToString("C"));
        }

        public abstract decimal CalcularFrete(decimal distanciaKm);
    }

    public class Livro : Produto
    {
        public Livro(string nome, decimal precoBase) : base(nome, precoBase) { }
        public override decimal CalcularFrete(decimal distanciaKm) => 5.00m;
    }

    public class Eletronico : Produto
    {
        public Eletronico(string nome, decimal precoBase) : base(nome, precoBase) { }
        public override decimal CalcularFrete(decimal distanciaKm) => 1.00m * distanciaKm;
    }

    public class Movel : Produto
    {
        public Movel(string nome, decimal precoBase) : base(nome, precoBase) { }
        public override decimal CalcularFrete(decimal distanciaKm) => (2.50m * distanciaKm) + 20.00m;
    }

    public static class Exercicio07
    {
        public static void Executar()
        {
            List<Produto> carrinho = new List<Produto>
            {
                new Livro("Dom Casmurro", 45.00m),
                new Eletronico("Fone Bluetooth", 150.00m),
                new Movel("Cadeira Gamer", 899.00m)
            };

            decimal distancia = 50m;
            decimal total = 0m;

            foreach (Produto p in carrinho)
            {
                p.ExibirResumo();
                decimal frete = p.CalcularFrete(distancia);
                Console.WriteLine("   frete: " + frete.ToString("C"));
                total += frete;
            }

            Console.WriteLine();
            Console.WriteLine("Frete total: " + total.ToString("C"));
        }
    }
}