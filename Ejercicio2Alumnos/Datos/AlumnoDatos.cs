using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class AlumnoDatos
    {
        private List<Alumno> alumnos = new List<Alumno>()
        {
            new Alumno
            {
                Legajo = 10042,
                Nombre = "Juan Perez",
                Condicion = "Aprobado"
            },

            new Alumno
            {
                Legajo = 10043,
                Nombre = "Maria Lopez",
                Condicion = "Regular"
            },

            new Alumno
            {
                Legajo = 10044,
                Nombre = "Pedro Gomez",
                Condicion = "Aprobado"
            }
        };

        public Alumno BuscarAlumno(int legajo)
        {
            return alumnos.FirstOrDefault(a => a.Legajo == legajo);
        }
    }
}