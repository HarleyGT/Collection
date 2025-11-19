using System;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProdutosEmEstoque
{
    //Classe
    class Produto
    {
        private string _name;
        public double Price { get; set; }
        public int Quant { get; set; }

        //Construtor
        public Produto(string nome, double preco, int quantidade)
        {
            _name = nome;
            Price = preco;
            Quant = quantidade;
        }
        

        //Propriedades
        public string Nome 
        { 
            get { return _name; } 
            set
            {
                if (value != null && value.Length > 1)
                {
                    _name = value;
                }
            }
        }
        public double Preco
        {
            get { return Price; }
        }
        public int Quantidade 
        {
            get { return Quant; }
        }


        //Metodos
        public double ValorTotalEmEstoque
        {
            get
            {
                return Price * Quant;
            }
        }
        public void AdicionarProdutos(int quantAlt)
        {
            Quant += quantAlt;
        }
        public void RemoverProdutos(int quantAlt)
        {
            Quant -= quantAlt;
        }
        public override string ToString()
        {
            return _name
                + $", $ {Price.ToString("F2", CultureInfo.InvariantCulture)}"
                + $", {Quant} unidades"
                + $", Total: $ {ValorTotalEmEstoque.ToString("F2", CultureInfo.InvariantCulture)}";
        }
    }
}
