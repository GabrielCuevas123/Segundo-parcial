using Segundo_parcial;
using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Segundo_parcial
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Configurar la conexión a la base de datos
            string connectionString = "Data Source=DESKTOP-851L5MV\\SQLEXPRESS01;Initial Catalog=EscuelaDB;Integrated Security=True";

            DataContext db = new DataContext(connectionString);

            // Consulta LINQ to SQL para obtener estudiantes mayores de 20 años
            var estudiantesMayoresDe20 =
                from estudiante in db.GetTable<Estudiantes>()
                where estudiante.Edad > 20
                select estudiante;

            Console.WriteLine("Estudiantes Mayores de 20 Años:");

            foreach (var estudiante in estudiantesMayoresDe20)
            {
                Console.WriteLine(estudiante.Nombre);
                Console.WriteLine();
                Console.WriteLine();



                // Consulta LINQ to SQL para obtener toda la informacion de los estudiantes desde el ID 1 hasta el ID 3.
                var estudiantes =
                from estud in db.GetTable<Estudiantes>()
                where estud.Id >= 1 && estud.Id <= 3
                select estud;

                Console.WriteLine("Estudiantes con ID entre 1 y 3:");

                foreach (var estud in estudiantes)
                {
                    Console.WriteLine($"ID: {estud.Id}");
                    Console.WriteLine($"Nombre: {estud.Nombre}");
                    Console.WriteLine($"Edad: {estud.Edad}");
                    Console.WriteLine("----------------------------");

                    Console.WriteLine();
                    Console.WriteLine();
                    
                }
            }
        }
    }
}