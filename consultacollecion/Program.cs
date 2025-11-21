using System;
using System.Collections.Generic;
using System.Linq;

namespace PracticaLINQ
{
    // 1. Definición de la Clase Estudiante
    public class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }

        // Método para mostrar información del estudiante
        public override string ToString()
        {
            return $"ID: {Id}, Nombre: {Nombre}, Edad: {Edad}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 2. Crear una Lista de Estudiantes
            List<Estudiante> estudiantes = new List<Estudiante>
            {
                new Estudiante { Id = 1, Nombre = "Ana", Edad = 20 },
                new Estudiante { Id = 2, Nombre = "Carlos", Edad = 22 },
                new Estudiante { Id = 3, Nombre = "Juan", Edad = 19 },
                new Estudiante { Id = 4, Nombre = "Maria", Edad = 21 },
                new Estudiante { Id = 5, Nombre = "Pedro", Edad = 23 },
                new Estudiante { Id = 6, Nombre = "Sofia", Edad = 18 },
                new Estudiante { Id = 7, Nombre = "Luis", Edad = 20 }
            };

            Console.WriteLine("=== PRÁCTICA DE CONSULTAS LINQ ===\n");

            // 3. FILTRADO DE DATOS
            Console.WriteLine("--- 1. FILTRADO DE DATOS ---");

            // Estudiantes mayores de 20 años
            var estudiantesMayoresDe20 = from estudiante in estudiantes
                                         where estudiante.Edad > 20
                                         select estudiante;

            Console.WriteLine("\nEstudiantes Mayores de 20 Años:");
            foreach (var estudiante in estudiantesMayoresDe20)
            {
                Console.WriteLine(estudiante.Nombre);
            }

            // Sintaxis de método alternativa
            var mayoresDe20Metodo = estudiantes.Where(e => e.Edad > 20);

            // Filtro adicional: Estudiantes entre 19 y 21 años
            var estudiantesRangoEdad = from estudiante in estudiantes
                                       where estudiante.Edad >= 19 && estudiante.Edad <= 21
                                       select estudiante;

            Console.WriteLine("\nEstudiantes entre 19 y 21 Años:");
            foreach (var estudiante in estudiantesRangoEdad)
            {
                Console.WriteLine($"{estudiante.Nombre} - {estudiante.Edad} años");
            }

            // 4. ORDENAMIENTO DE DATOS
            Console.WriteLine("\n--- 2. ORDENAMIENTO DE DATOS ---");

            // Ordenar por nombre (ascendente)
            var estudiantesOrdenados = from estudiante in estudiantes
                                       orderby estudiante.Nombre
                                       select estudiante;

            Console.WriteLine("\nEstudiantes Ordenados por Nombre (A-Z):");
            foreach (var estudiante in estudiantesOrdenados)
            {
                Console.WriteLine(estudiante.Nombre);
            }

            // Ordenar por edad (descendente)
            var estudiantesOrdenadosEdadDesc = from estudiante in estudiantes
                                               orderby estudiante.Edad descending
                                               select estudiante;

            Console.WriteLine("\nEstudiantes Ordenados por Edad (Mayor a Menor):");
            foreach (var estudiante in estudiantesOrdenadosEdadDesc)
            {
                Console.WriteLine($"{estudiante.Nombre} - {estudiante.Edad} años");
            }

            // Ordenamiento múltiple
            var ordenamientoMultiple = from estudiante in estudiantes
                                       orderby estudiante.Edad, estudiante.Nombre
                                       select estudiante;

            Console.WriteLine("\nOrdenados por Edad y luego por Nombre:");
            foreach (var estudiante in ordenamientoMultiple)
            {
                Console.WriteLine(estudiante.ToString());
            }

            // 5. PROYECCIÓN DE DATOS
            Console.WriteLine("\n--- 3. PROYECCIÓN DE DATOS ---");

            // Proyectar solo los nombres
            var nombresEstudiantes = from estudiante in estudiantes
                                     select estudiante.Nombre;

            Console.WriteLine("\nNombres de los Estudiantes:");
            foreach (var nombre in nombresEstudiantes)
            {
                Console.WriteLine(nombre);
            }

            // Proyección con tipo anónimo
            var proyeccionNombreEdad = from estudiante in estudiantes
                                       select new { estudiante.Nombre, estudiante.Edad };

            Console.WriteLine("\nProyección Nombre y Edad:");
            foreach (var item in proyeccionNombreEdad)
            {
                Console.WriteLine($"{item.Nombre}: {item.Edad} años");
            }

            // Proyección con transformación
            var estudiantesInfo = from estudiante in estudiantes
                                  select new
                                  {
                                      NombreCompleto = estudiante.Nombre.ToUpper(),
                                      Categoria = estudiante.Edad >= 21 ? "Adulto" : "Joven"
                                  };

            Console.WriteLine("\nEstudiantes con Categoría:");
            foreach (var info in estudiantesInfo)
            {
                Console.WriteLine($"{info.NombreCompleto} - {info.Categoria}");
            }

            // 6. CONSULTAS ADICIONALES PARA PRACTICAR
            Console.WriteLine("\n--- 4. CONSULTAS ADICIONALES ---");

            // Contar estudiantes
            int totalEstudiantes = estudiantes.Count();
            Console.WriteLine($"\nTotal de Estudiantes: {totalEstudiantes}");

            // Promedio de edad
            double promedioEdad = estudiantes.Average(e => e.Edad);
            Console.WriteLine($"Promedio de Edad: {promedioEdad:F2} años");

            // Edad máxima y mínima
            int edadMaxima = estudiantes.Max(e => e.Edad);
            int edadMinima = estudiantes.Min(e => e.Edad);
            Console.WriteLine($"Edad Máxima: {edadMaxima} años");
            Console.WriteLine($"Edad Mínima: {edadMinima} años");

            // Primer estudiante
            var primerEstudiante = estudiantes.First();
            Console.WriteLine($"\nPrimer Estudiante: {primerEstudiante.Nombre}");

            // Último estudiante
            var ultimoEstudiante = estudiantes.Last();
            Console.WriteLine($"Último Estudiante: {ultimoEstudiante.Nombre}");

            // Buscar estudiante específico
            var estudianteBuscado = estudiantes.FirstOrDefault(e => e.Nombre == "Maria");
            if (estudianteBuscado != null)
            {
                Console.WriteLine($"\nEstudiante Encontrado: {estudianteBuscado.ToString()}");
            }

            // Agrupar por edad
            var agrupadosPorEdad = from estudiante in estudiantes
                                   group estudiante by estudiante.Edad into grupoEdad
                                   select new { Edad = grupoEdad.Key, Cantidad = grupoEdad.Count() };

            Console.WriteLine("\nEstudiantes Agrupados por Edad:");
            foreach (var grupo in agrupadosPorEdad)
            {
                Console.WriteLine($"Edad {grupo.Edad}: {grupo.Cantidad} estudiante(s)");
            }

            // Verificar si existe algún estudiante menor de 18
            bool hayMenoresDe18 = estudiantes.Any(e => e.Edad < 18);
            Console.WriteLine($"\n¿Hay estudiantes menores de 18? {(hayMenoresDe18 ? "Sí" : "No")}");

            // Verificar si todos son mayores de edad
            bool todosMayoresDeEdad = estudiantes.All(e => e.Edad >= 18);
            Console.WriteLine($"¿Todos son mayores de edad (18+)? {(todosMayoresDeEdad ? "Sí" : "No")}");

            Console.WriteLine("\n=== FIN DE LA PRÁCTICA ===");
            Console.ReadKey();
        }
    }
}