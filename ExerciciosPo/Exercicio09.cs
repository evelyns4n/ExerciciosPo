using System;
using System.Collections.Generic;

namespace ExerciciosPo
{
    // Classe simples que representa uma venda.
    public class Venda
    {
        public string Produto { get; set; }
        public decimal Valor { get; set; }

        public Venda(string produto, decimal valor)
        {
            Produto = produto;
            Valor = valor;
        }
    }

    // Contrato de ENTRADA: de onde vem os dados.
    public interface IFonteDados
    {
        List<Venda> BuscarVendas();
    }

    // Contrato de SAIDA: em qual formato o relatorio e gerado.
    public interface IExportadorRelatorio
    {
        void Exportar(List<Venda> vendas);
    }

    // --- Fontes de dados possiveis ---

    public class FonteBancoDados : IFonteDados
    {
        public List<Venda> BuscarVendas()
        {
            Console.WriteLine("[Fonte] Consultando vendas no banco de dados...");
            return new List<Venda>
            {
                new Venda("Notebook", 3500.00m),
                new Venda("Mouse", 90.00m)
            };
        }
    }

    public class FonteArquivoTexto : IFonteDados
    {
        public List<Venda> BuscarVendas()
        {
            Console.WriteLine("[Fonte] Lendo vendas de um arquivo texto...");
            return new List<Venda>
            {
                new Venda("Teclado", 150.00m)
            };
        }
    }

    public class FonteApiExterna : IFonteDados
    {
        public List<Venda> BuscarVendas()
        {
            Console.WriteLine("[Fonte] Buscando vendas em uma API externa...");
            return new List<Venda>
            {
                new Venda("Monitor", 900.00m),
                new Venda("Webcam", 220.00m)
            };
        }
    }

    // --- Formatos de exportacao possiveis ---

    public class ExportadorPdf : IExportadorRelatorio
    {
        public void Exportar(List<Venda> vendas)
        {
            Console.WriteLine("[Saida] Gerando relatorio em PDF:");
            foreach (Venda v in vendas)
                Console.WriteLine("  - " + v.Produto + ": " + v.Valor.ToString("C"));
        }
    }

    public class ExportadorCsv : IExportadorRelatorio
    {
        public void Exportar(List<Venda> vendas)
        {
            Console.WriteLine("[Saida] Gerando relatorio em CSV:");
            Console.WriteLine("  Produto;Valor");
            foreach (Venda v in vendas)
                Console.WriteLine("  " + v.Produto + ";" + v.Valor);
        }
    }

    public class ExportadorJson : IExportadorRelatorio
    {
        public void Exportar(List<Venda> vendas)
        {
            Console.WriteLine("[Saida] Gerando relatorio em JSON:");
            Console.WriteLine("  [");
            for (int i = 0; i < vendas.Count; i++)
            {
                Venda v = vendas[i];
                string virgula = i < vendas.Count - 1 ? "," : "";
                Console.WriteLine("    { \"produto\": \"" + v.Produto + "\", \"valor\": " + v.Valor + " }" + virgula);
            }
            Console.WriteLine("  ]");
        }
    }

    // O gerador so conhece os contratos. Recebe a fonte e o exportador
    // prontos pelo construtor (injecao de dependencia).
    public class GeradorRelatorio
    {
        private IFonteDados fonte;
        private IExportadorRelatorio exportador;

        public GeradorRelatorio(IFonteDados fonte, IExportadorRelatorio exportador)
        {
            this.fonte = fonte;
            this.exportador = exportador;
        }

        public void GerarRelatorio()
        {
            List<Venda> vendas = fonte.BuscarVendas();
            exportador.Exportar(vendas);
        }
    }

    public static class Exercicio09
    {
        public static void Executar()
        {
            // Combinacao 1: dados do banco, saida em PDF.
            Console.WriteLine(">> Banco de dados + PDF");
            new GeradorRelatorio(new FonteBancoDados(), new ExportadorPdf()).GerarRelatorio();
            Console.WriteLine();

            // Combinacao 2: dados de API, saida em CSV. O gerador nao mudou.
            Console.WriteLine(">> API externa + CSV");
            new GeradorRelatorio(new FonteApiExterna(), new ExportadorCsv()).GerarRelatorio();
            Console.WriteLine();

            // Combinacao 3: dados de arquivo, saida em JSON.
            Console.WriteLine(">> Arquivo texto + JSON");
            new GeradorRelatorio(new FonteArquivoTexto(), new ExportadorJson()).GerarRelatorio();
        }
    }
}