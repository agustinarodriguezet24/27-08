using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Negocio;

namespace Datos
{
    public class ProductoDatos
    {
        private List<Producto> productos = new List<Producto>()
        {
            new Producto
            {
                Codigo = "PROD-101",
                Nombre = "Teclado",
                Precio = 25000
            },

            new Producto
            {
                Codigo = "PROD-102",
                Nombre = "Mouse",
                Precio = 15000
            },

            new Producto
            {
                Codigo = "PROD-103",
                Nombre = "Monitor",
                Precio = 180000
            }
        };

        public Producto BuscarProducto(string codigo)
        {
            return productos.FirstOrDefault(p => p.Codigo == codigo);
        }
    }
}