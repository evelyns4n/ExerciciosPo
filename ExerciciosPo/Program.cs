using System;
using System.Globalization;
using System.Threading;

namespace ExerciciosPo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Garante que valores em R$ saiam certos em qualquer maquina.
            Thread.CurrentThread.CurrentCulture = new CultureInfo("pt-BR");

            while (true)
            {
                Console.WriteLine("=======================================");
                Console.WriteLine("   EXERCICIOS DE INTERFACE (C#)");
                Console.WriteLine("=======================================");
                Console.WriteLine(" 1 - IAnimal (Cachorro, Gato, Passaro)");
                Console.WriteLine(" 2 - IFormaGeometrica");
                Console.WriteLine(" 3 - IReprodutorMultimidia");
                Console.WriteLine(" 4 - IProcessadorPagamento");
                Console.WriteLine(" 5 - ITransporte");
                Console.WriteLine(" 6 - INotificador (Email/SMS/WhatsApp)");
                Console.WriteLine(" 7 - IFretavel (Carrinho de Compras)");
                Console.WriteLine(" 8 - Habilidades de RPG");
                Console.WriteLine(" 9 - Gerador de Relatorios Desacoplado");
                Console.WriteLine(" 0 - Sair");
                Console.Write("Escolha uma opcao: ");

                string opcao = Console.ReadLine();
                Console.WriteLine();

                switch (opcao)
                {
                    case "1": Exercicio01.Executar(); break;
                    case "2": Exercicio02.Executar(); break;
                    case "3": Exercicio03.Executar(); break;
                    case "4": Exercicio04.Executar(); break;
                    case "5": Exercicio05.Executar(); break;
                    case "6": Exercicio06.Executar(); break;
                    case "7": Exercicio07.Executar(); break;
                    case "8": Exercicio08.Executar(); break;
                    case "9": Exercicio09.Executar(); break;
                    case "0":
                        Console.WriteLine("Encerrando. Ate mais!");
                        return;
                    default:
                        Console.WriteLine("Opcao invalida. Tente novamente.");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Pressione Enter para voltar ao menu...");
                Console.ReadLine();
                Console.WriteLine();
            }
        }
    }
}