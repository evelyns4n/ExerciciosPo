using System;
using System.Collections.Generic;

namespace ExerciciosPo
{
    public interface IReprodutorMultimidia
    {
        void Play();
        void Pause();
        void Stop();
        void Avancar(int segundos);
    }

    public class PlayerMP3 : IReprodutorMultimidia
    {
        public void Play() => Console.WriteLine("MP3: tocando audio.");
        public void Pause() => Console.WriteLine("MP3: audio pausado.");
        public void Stop() => Console.WriteLine("MP3: reproducao parada.");
        public void Avancar(int segundos) => Console.WriteLine("MP3: avancando " + segundos + "s na faixa.");
    }

    public class PlayerVideo : IReprodutorMultimidia
    {
        public void Play() => Console.WriteLine("Video: reproduzindo imagem e som.");
        public void Pause() => Console.WriteLine("Video: video pausado no frame atual.");
        public void Stop() => Console.WriteLine("Video: reproducao encerrada.");
        public void Avancar(int segundos) => Console.WriteLine("Video: pulando " + segundos + "s a frente.");
    }

    public class PlayerStreaming : IReprodutorMultimidia
    {
        public void Play() => Console.WriteLine("Streaming: iniciando buffer e reproducao online.");
        public void Pause() => Console.WriteLine("Streaming: pausado (mantendo conexao).");
        public void Stop() => Console.WriteLine("Streaming: transmissao interrompida.");
        public void Avancar(int segundos) => Console.WriteLine("Streaming: buscando +" + segundos + "s (pode recarregar o buffer).");
    }

    public static class Exercicio03
    {
        public static void Executar()
        {
            List<IReprodutorMultimidia> players = new List<IReprodutorMultimidia>
            {
                new PlayerMP3(),
                new PlayerVideo(),
                new PlayerStreaming()
            };

            foreach (IReprodutorMultimidia player in players)
            {
                Console.WriteLine(">> " + player.GetType().Name);
                player.Play();
                player.Avancar(10);
                player.Pause();
                player.Stop();
                Console.WriteLine();
            }
        }
    }
}