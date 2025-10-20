using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exemplo_dia_da_semana
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1° passo - variaveis
            int diadasemana;

            //2° passo - entrada de dados
            Console.WriteLine("Digite um número de 1 a 7: ");
            diadasemana = int.Parse(Console.ReadLine());

            //3° passo - saida de dados
            switch (diadasemana) 
            {
                case 1:
                    Console.WriteLine("Dia da semana - Domingo.");
                    break;
                case 2:
                    Console.WriteLine("Dia da semana - Segunda feira.");
                    break;
                case 3:
                    Console.WriteLine("Dia da semana - Terça feira.");
                    break;
                case 4:
                    Console.WriteLine("Dia da semana - Quarta feira.");
                    break;
                case 5:
                    Console.WriteLine("Dia da semana - Quinta feira.");
                    break;
                case 6:
                    Console.WriteLine("Dia da semana - Sexta feira.");
                    break;
                case 7:
                    Console.WriteLine("Dia da semana - Sábado.");
                    break;
                case 8:
                    Console.WriteLine("Finalizando o programa...");
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Valor invalido!!!");
                    break;
            }
        }
    }
}
