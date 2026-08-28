using System;
using Negocio;

namespace Presentacion
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese el legajo del alumno: ");
            int legajo = int.Parse(Console.ReadLine());

            AlumnoNegocio negocio = new AlumnoNegocio();

            Alumno alumno = negocio.BuscarAlumno(legajo);

            if (alumno != null)
            {
                Console.WriteLine("Nombre: " + alumno.Nombre);
                Console.WriteLine("Condición: " + alumno.Condicion);
            }
            else
            {
                Console.WriteLine("Alumno no encontrado o legajo inválido.");
            }

            Console.ReadKey();
        }
    }
}