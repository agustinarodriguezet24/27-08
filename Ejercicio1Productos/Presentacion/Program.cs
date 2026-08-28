using System;
using Negocio;

namespace Presentacion
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese el código del producto: ");
            string codigo = Console.ReadLine();

            ProductoNegocio negocio = new ProductoNegocio();

            Producto producto = negocio.BuscarProducto(codigo);

            if (producto != null)
            {
                Console.WriteLine("Nombre: " + producto.Nombre);
                Console.WriteLine("Precio: $" + producto.Precio);
            }
            else
            {
                Console.WriteLine("Producto no encontrado o código inválido.");
            }

            Console.ReadKey();
        }
    }
}