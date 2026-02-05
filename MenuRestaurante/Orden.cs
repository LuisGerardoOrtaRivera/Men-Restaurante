using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MenuRestaurante
{
    internal class Orden
    {
        public int IdOrden { get; set; }
        public List<Producto> Productos { get; set; } = new List<Producto>();

        public Orden() { }

        public void AgregarProducto(Producto p) 
        {
            Productos.Add(p);
        }

        public double CalcularTotal() 
        {
            double total = 0;
            foreach (Producto p in Productos) 
            {
                total += p.Precio;
            }
            return total;
        }

        public void MostrarOrden()
        {
            Console.WriteLine($"Orden #{IdOrden}");
            foreach (var p in Productos)
                Console.WriteLine($"- {p.Nombre} (${p.Precio})");
            Console.WriteLine($"Total: ${CalcularTotal()}");
        }



    }
}
