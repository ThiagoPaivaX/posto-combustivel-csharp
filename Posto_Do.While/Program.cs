using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Posto_Do.While
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string resp, tipo;
            double G = 7.00, A = 6.00, D = 5.00, total = 0, litros = 0;
            double totalG = 0, totalA = 0, totalD = 0;

            do
            {
                Console.WriteLine("Digite quantos litros deseja abastecer : ");
                litros = double.Parse(Console.ReadLine());
                Console.WriteLine("Digite o tipo de combustível : G - Gasolina, A - Álcool, D - Diesel : ");
                tipo = Console.ReadLine().ToUpper();

                if (tipo == "G")
                {
                    totalG += G * litros;
                    Console.WriteLine("Seu Veículo foi abastecido com Gasolina.");

                }
                else if (tipo == "A")
                {
                    totalA += A * litros;
                    Console.WriteLine("Seu Veículo foi abastecido com Alcool.");
                }
                else if (tipo == "D")
                {
                    totalD += D * litros;
                    Console.WriteLine("Seu Veículo foi abastecido com Diesel.");
                }
                else
                {
                    Console.WriteLine("Tipo de combustível inválido.");
                }

                Console.WriteLine("Deseja abastecer novamente ? S - Sim, N - Não : ");
                resp = Console.ReadLine().ToUpper();

            } while (resp == "S");

            total = totalG + totalA + totalD;

            Console.WriteLine("Valor total abastecido por tipo de combustível : ");
            Console.WriteLine("Gasolina : " + totalG.ToString("C"));
            Console.WriteLine("Álcool : " + totalA.ToString("C"));
            Console.WriteLine("Diesel : " + totalD.ToString("C"));
            Console.WriteLine("Valor total abastecido : " + total.ToString("C"));

            Console.ReadKey();

        }
    }
}
