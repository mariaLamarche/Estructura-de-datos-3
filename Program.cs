using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Numeros
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numeros = new int[6];
            numeros[0] = 10;
            numeros[1] = 20;
            numeros[2] = 30;
            numeros[3] = 40;
            numeros[4] = 50;
            numeros[5] = 60;
            Console.WriteLine("Arreglo original:" + String.Join(",", numeros));
            Console.Write("Arreglo en orden inverso: ");

            for (int i = numeros.Length - 1; i >= 0; i--)
            {
                Console.Write(numeros[i] + " ");
            }
        }
    }
}
