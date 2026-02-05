using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MenuRestaurante
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Producto> menu = new List<Producto>
        {
            new Producto(1, "Tacos", 40),
            new Producto(2, "Hamburguesa", 80),
            new Producto(3, "Refresco", 20),
            new Producto(4,"Pizza",75),
            new Producto(5,"Torta",45)
        };

            Orden orden = new Orden { IdOrden = 1 };

            Console.WriteLine("=== Menú del Restaurante ===");
            foreach (var p in menu) p.MostrarInfo();

            Console.WriteLine("Seleccione productos por Id(numero) (0 para terminar):");
            int opcion;
            do
            {
                opcion = int.Parse(Console.ReadLine());
                var producto = menu.FirstOrDefault(p => p.Id == opcion);
                if (producto != null) orden.AgregarProducto(producto);
            } while (opcion != 0);

            orden.MostrarOrden();
            Console.ReadKey();

        }
    }
}
