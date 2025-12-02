using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace practi_sem_12
{
    internal class Program
    {
        
        public static void Main(string[] args)
        {
            int[] edades = { 40, 35, 26, 78, 45, 29, 72 };

            
            Console.WriteLine("ESTAS SON LAS EDADES");

            for(int i = 0; i < edades.Length; i++)
            {
                Console.Write(edades[i]+ ", ");
            }
            Console.WriteLine("\nESTAS SON LAS EDADES ORDENADAS");
            Ordenada(edades);

            Console.Write("\nIngrese la edad que desea buscar: ");
            int buscada = int.Parse(Console.ReadLine());
            Buscar(edades, buscada); 
        }
        public static void Ordenada(int[] edades)
        {
            for (int i = 0; i < edades.Length - 1; i++)
            {
                for (int j = 0; j < edades.Length - i - 1; j++)
                {
                    if (edades[i] > edades[j + 1])
                    {
                        int temp = edades[i];
                        edades[i] = edades[j + 1];
                        edades[j + 1] = temp;
                    }

                }
            }
            for (int i = 0;i < edades.Length; i++)
            {
                Console.Write(edades[i] + ", ");
            }
            
        }

        public static void Buscar(int[] edades,  int buscada)
        {
            bool buscar = false;

            for (int i = 0; i < edades.Length; i++)
            {
                if(buscada == edades[i])
                {
                    Console.WriteLine($"Edad {buscada} encontrada en la posición {i + 1}");
                    buscar = true;
                    break;
                }

            }

            if (!buscar)
                Console.WriteLine("Numero no encontrado");
        }
    }
}
