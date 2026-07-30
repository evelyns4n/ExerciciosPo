using System;
using System.Collections.Generic;

namespace ExerciciosPo
{
    public interface IProcessadorPagamento
    {
        void ProcessarPagamento(decimal valor);
        void CancelarPagamento();
    }

    public class ProcessadorCartaoCredito : IProcessadorPagamento
    {
        public void ProcessarPagamento(decimal valor)
            => Console.WriteLine("Cartao de Credito: autorizando pagamento de " + valor.ToString("C") + " junto a operadora.");

        public void CancelarPagamento()
            => Console.WriteLine("Cartao de Credito: estorno solicitado a operadora.");
    }

    public class ProcessadorPayPal : IProcessadorPagamento
    {
        public void ProcessarPagamento(decimal valor)
            => Console.WriteLine("PayPal: debitando " + valor.ToString("C") + " da conta do cliente.");

        public void CancelarPagamento()
            => Console.WriteLine("PayPal: devolucao do valor para a carteira PayPal.");
    }

    public class ProcessadorBoleto : IProcessadorPagamento
    {
        public void ProcessarPagamento(decimal valor)
            => Console.WriteLine("Boleto: gerando boleto no valor de " + valor.ToString("C") + " com vencimento em 3 dias.");

        public void CancelarPagamento()
            => Console.WriteLine("Boleto: cancelando boleto ainda nao compensado.");
    }

    public static class Exercicio04
    {
        public static void Executar()
        {
            List<IProcessadorPagamento> processadores = new List<IProcessadorPagamento>
            {
                new ProcessadorCartaoCredito(),
                new ProcessadorPayPal(),
                new ProcessadorBoleto()
            };

            foreach (IProcessadorPagamento processador in processadores)
            {
                processador.ProcessarPagamento(199.90m);
                processador.CancelarPagamento();
                Console.WriteLine();
            }
        }
    }
}