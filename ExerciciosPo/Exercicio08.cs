using System;
using System.Collections.Generic;

namespace ExerciciosPo
{
    // Interfaces pequenas e separadas, uma por habilidade.
    public interface IAtacante { void Atacar(); }
    public interface ICurador { void Curar(); }
    public interface IVoador { void Voar(); }

    // Dragao: ataca e voa.
    public class Dragao : IAtacante, IVoador
    {
        public void Atacar() => Console.WriteLine("Dragao: cospe fogo no inimigo!");
        public void Voar() => Console.WriteLine("Dragao: alca voo sobre o campo de batalha.");
    }

    // Mago: ataca e cura (NAO voa, porque nao assina IVoador).
    public class Mago : IAtacante, ICurador
    {
        public void Atacar() => Console.WriteLine("Mago: lanca uma bola de fogo!");
        public void Curar() => Console.WriteLine("Mago: conjura um feitico de cura.");
    }

    // Paladino: ataca, cura e voa (montaria alada).
    public class Paladino : IAtacante, ICurador, IVoador
    {
        public void Atacar() => Console.WriteLine("Paladino: golpeia com a espada sagrada!");
        public void Curar() => Console.WriteLine("Paladino: abencoa e restaura vida.");
        public void Voar() => Console.WriteLine("Paladino: sobe na montaria alada e voa.");
    }

    public static class Exercicio08
    {
        // Recebe QUALQUER personagem capaz de atacar e executa o ataque em lote.
        public static void AtacarEmLote(List<IAtacante> atacantes)
        {
            Console.WriteLine(">> Todos os atacantes agem:");
            foreach (IAtacante atacante in atacantes)
            {
                atacante.Atacar();
            }
        }

        public static void Executar()
        {
            Dragao dragao = new Dragao();
            Mago mago = new Mago();
            Paladino paladino = new Paladino();

            // Agrupamos pelo comportamento comum: todos sabem atacar.
            List<IAtacante> atacantes = new List<IAtacante> { dragao, mago, paladino };
            AtacarEmLote(atacantes);

            Console.WriteLine();
            Console.WriteLine(">> Habilidades especificas:");

            // So quem assina IVoador entra nesta lista.
            List<IVoador> voadores = new List<IVoador> { dragao, paladino };
            foreach (IVoador voador in voadores)
            {
                voador.Voar();
            }

            // So quem assina ICurador entra nesta lista.
            List<ICurador> curadores = new List<ICurador> { mago, paladino };
            foreach (ICurador curador in curadores)
            {
                curador.Curar();
            }
        }
    }
}