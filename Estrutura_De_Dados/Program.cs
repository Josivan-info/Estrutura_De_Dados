using System;
using System.Text;

namespace Estrutura_De_Dados
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Digite o seu nome :");
            string Nome = Console.ReadLine();
            Console.WriteLine(" Ola "  + Nome);

            Console.WriteLine("Qual é a Sua idade? ");
            String Idade = Console.ReadLine();
            Console.WriteLine(" Você tem "  + Idade + " Anos de idade ");
           
            Console.ReadKey();
        }
    }
}