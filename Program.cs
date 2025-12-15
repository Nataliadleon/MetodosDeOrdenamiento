using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosDeOrdenamiento
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== PROGRAMA DE ORDENAMIENTO ===");
            Console.Write("¿Cuántos números aleatorios deseas generar?: ");
            int n = int.Parse(Console.ReadLine());


            int[] numeros = GenerarNumeros(n);


            Console.WriteLine("\nArreglo original:");
            MostrarArreglo(numeros);


            Console.WriteLine("\nElige el algoritmo de ordenamiento:");
            Console.WriteLine("1. Burbuja");
            Console.WriteLine("2. Inserción");
            Console.WriteLine("3. Selección");
            Console.WriteLine("4. QuickSort");
            Console.Write("Opción: ");


            int opcion = int.Parse(Console.ReadLine());
            int[] copia = (int[])numeros.Clone();


            switch (opcion)
            {
                case 1:
                    Order.BubbleSort(copia);
                    break;
                case 2:
                    Order.InsertionSort(copia);
                    break;
                case 3:
                    Order.SelectionSort(copia);
                    break;
                case 4:
                    Order.QuickSort(copia, 0, copia.Length - 1);
                    break;
                default:
                    Console.WriteLine("Opción no válida");
                    return;
            }


            Console.WriteLine("\nArreglo ordenado:");
            MostrarArreglo(copia);


            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }


        static int[] GenerarNumeros(int cantidad)
        {
            Random rnd = new Random();
            int[] arr = new int[cantidad];


            for (int i = 0; i < cantidad; i++)
                arr[i] = rnd.Next(1, 100);


            return arr;
        }


        static void MostrarArreglo(int[] arr)
        {
            foreach (int num in arr)
                Console.Write(num + " ");
            Console.WriteLine();
        }
    }
    
}
