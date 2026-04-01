using System;
using System.Collections.Generic;
using System.Text;

namespace exemplos_cmc
{
    internal class Janela//Categoria, Modelo ou forma de uma Janela
    {
        public string cor;
        public string material;
        public string tipoDeAbertura; //Atributos da Janela
        public int largura;
        public int altura;
        public void mostrarInformacoes()//criamos um método
   
        {
            Console.WriteLine($"A cor da janela é {cor}, feita de {material}" +
                $" que possui o tipo de abertura {tipoDeAbertura}, suas dimensões" +
                $" são {largura} de largura por {altura} de altura.");
        }
    }
}
