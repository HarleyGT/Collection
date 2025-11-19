// See https://aka.ms/new-console-template for more information
using System;
using System.Globalization;
using System.Text.Json.Serialization.Metadata;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProdutosEmEstoque
{
    class Program
    {
        static void Main(string[] args)
        {
            //Cascadia
            // => ==> >= <= != === !== <=<
            // && || <>


            // Define a cultura global como InvariantCulture (usa "." como separador decimal)
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

            Console.WriteLine("Entre os dados do produto: ");
            Console.Write("Nome: ");
            string nome = Console.ReadLine();
            Console.Write("Preço: ");
            double preco = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.Write("Quantidade no estoque: ");
            int quantidade = int.Parse(Console.ReadLine());

            Produto prod = new Produto(nome, preco, quantidade);


            Console.WriteLine("\nDados do produto: " + prod + "\n");

            Console.Write("Digite o número a ser adicionado ao estoque: ");
            int quantAlt = int.Parse(Console.ReadLine());
            prod.AdicionarProdutos(quantAlt);
            Console.WriteLine("\nDados Atualizados: " + prod + "\n");

            Console.Write("Digite o número a ser removido do estoque: ");
            quantAlt = int.Parse(Console.ReadLine());
            prod.RemoverProdutos(quantAlt);
            Console.WriteLine("\nDados do produto: " + prod + "\n");
        }
    }
}