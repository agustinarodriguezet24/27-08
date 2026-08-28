using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;

namespace Negocio
{
    public class AlumnoNegocio
    {
        private AlumnoDatos datos = new AlumnoDatos();

        public Alumno BuscarAlumno(int legajo)
        {
            if (legajo <= 0)
            {
                return null;
            }

            return datos.BuscarAlumno(legajo);
        }
    }
}
