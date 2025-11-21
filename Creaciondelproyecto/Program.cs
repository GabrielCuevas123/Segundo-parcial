using System;
using System.Collections.Generic;
using System.Linq;

namespace TallerLINQ
{
    class Program
    {
        static void Main(string[] args)
        {
            // ------------------------------------------------------------
            // EJEMPLO: Creación del Proyecto
            // ------------------------------------------------------------
            // 1. Abrir Visual Studio
            // 2. Seleccionar "Crear un nuevo proyecto"
            // 3. Elegir "Aplicación de Consola (.NET Core)" o ".NET Framework"
            // 4. Darle un nombre, por ejemplo: TallerLINQ
            // 5. Hacer clic en "Crear"
            // ------------------------------------------------------------

            Console.WriteLine("=== Ejemplo de uso de LINQ en C# ===\n");

            // Colección de datos para usar con LINQ
            List<int> numeros = new List<int> { 5, 10, 2, 20, 15, 8, 1, 30 };

            // ------------------------------------------------------------
            // EJEMPLO DE CONSULTA LINQ:
            // Filtrar los números mayores que 10 y ordenarlos
            // ------------------------------------------------------------
            var mayoresQue10 = numeros
                               .Where(n => n > 10)     // Filtrar
                               .OrderBy(n => n);        // Ordenar ascendentemente

            Console.WriteLine("Números mayores que 10 (ordenados):");

            foreach (var num in mayoresQue10)
            {
                Console.WriteLine(num);
            }

            // ------------------------------------------------------------
            // OTRO EJEMPLO: Proyección con Select
            // Crear una lista que muestre el doble de cada número
            // ------------------------------------------------------------
            var dobles = numeros.Select(n => n * 2);

            Console.WriteLine("\nLista de números multiplicados por 2:");
            foreach (var d in dobles)
            {
                Console.WriteLine(d);
            }

            // ------------------------------------------------------------
            // FIN DEL PROGRAMA
            // ------------------------------------------------------------
            Console.WriteLine("\nProceso finalizado...");
            Console.ReadKey();
        }
    }
}
