namespace Tarea2
{
    class Program
    {
        static int BSecuencial(int[] arreglo, int valor, out int comparaciones)
        {
            comparaciones = 0;

            for (int i = 0; i < arreglo.Length; i++)
            {
                comparaciones++;
                if (arreglo[i] == valor)
                    return i;
            }

            return -1;
        }

        static int BBinaria(int[] arreglo, int valor, out int comparaciones)
        {
            int izquierda = 0;
            int derecha = arreglo.Length - 1;
            comparaciones = 0;

            while (izquierda <= derecha)
            {
                int medio = (izquierda + derecha) / 2;
                comparaciones++;

                if (arreglo[medio] == valor)
                    return medio;

                if (arreglo[medio] < valor)
                    izquierda = medio + 1;
                else
                    derecha = medio - 1;
            }

            return -1;
        }

        static int IntOnly(string mensaje)
        {
            int numero;
            string? entrada;

            do
            {
                Console.Write(mensaje);
                entrada = Console.ReadLine();

                if (entrada == null || !int.TryParse(entrada, out numero))
                {
                    Console.WriteLine("El valor no es un numero o no es entero. Intente de nuevo.");
                }

            } while (entrada == null || !int.TryParse(entrada, out numero));

            return numero;
        }

        static void Main()
        {
            int n = IntOnly("Ingrese la cantidad de numeros: ");

            int[] datos = new int[n];

            for (int i = 0; i < n; i++)
            {
                datos[i] = IntOnly($"Ingresa el numero {i + 1}: ");
            }

            int valorBuscado = IntOnly("Numero que quieres buscar: ");

            int compSecuencial;
            int posSecuencial = BSecuencial(datos, valorBuscado, out compSecuencial);

            int[] datosOrdenados = (int[])datos.Clone();
            Array.Sort(datosOrdenados);

            int compBinaria;
            int posBinaria = BBinaria(datosOrdenados, valorBuscado, out compBinaria);

            Console.WriteLine("\nBusquesa Secuencial");
            if (posSecuencial != -1)
                Console.WriteLine($"Numero en la posición {posSecuencial}");
            else
                Console.WriteLine("No se encontro el Numero");

            Console.WriteLine("\nOrden para búsqueda binaria:");
            foreach (int num in datosOrdenados)
                Console.Write(num + " ");
            Console.WriteLine(""); //Vacio Void

            Console.WriteLine("\nBusqueda Binaria");
            if (posBinaria != -1)
                Console.WriteLine($"Numero en la posición {posBinaria}");
            else
                Console.WriteLine("No se encontro el Numero");
        }
    }
}
