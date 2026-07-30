using System;
using System.Collections.Generic;

namespace ExerciciosPo
{
    public interface INotificador
    {
        void EnviarMensagem(string destinatario, string mensagem);
    }

    public class NotificadorEmail : INotificador
    {
        public void EnviarMensagem(string destinatario, string mensagem)
            => Console.WriteLine("[E-MAIL] Para " + destinatario + ": " + mensagem);
    }

    public class NotificadorSMS : INotificador
    {
        public void EnviarMensagem(string destinatario, string mensagem)
            => Console.WriteLine("[SMS] Para " + destinatario + ": " + mensagem);
    }

    public class NotificadorWhatsApp : INotificador
    {
        public void EnviarMensagem(string destinatario, string mensagem)
            => Console.WriteLine("[WHATSAPP] Para " + destinatario + ": " + mensagem);
    }

    public static class Exercicio06
    {
        public static void Executar()
        {
            // Uma lista com um canal de cada tipo.
            List<INotificador> canais = new List<INotificador>
            {
                new NotificadorEmail(),
                new NotificadorSMS(),
                new NotificadorWhatsApp()
            };

            string destinatario = "Evelyn";
            string mensagem = "Sua presenca no evento foi confirmada!";

            // O mesmo laco dispara a mensagem por todos os canais.
            foreach (INotificador canal in canais)
            {
                canal.EnviarMensagem(destinatario, mensagem);
            }
        }
    }
}