using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;

namespace Negocio
{
    public class ProductoNegocio
    {
        private ProductoDatos datos = new ProductoDatos();

        public Producto BuscarProducto(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                return null;
            }

            if (!codigo.StartsWith("PROD-"))
            {
                return null;
            }

            return datos.BuscarProducto(codigo);
        }
    }
}
