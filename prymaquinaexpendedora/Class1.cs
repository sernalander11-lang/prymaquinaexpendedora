using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prymaquinaexpendedora
{
    internal class producto
    {
        private string nombre;
        private decimal precio;
        private int existencias;

        public producto(string nombre, decimal precio, int existencias)
        {
            this.nombre = nombre;
            this.precio = precio;
            this.existencias = existencias;
        }
        public void comprar (int cantidad)
        {
            if(existencias>= cantidad)
            {
                existencias = existencias - cantidad;
                decimal total = cantidad * precio;
                Console.WriteLine("total a pagar"+total);
            }
            else
            {
                Console.WriteLine("ya no ahi el producto");
            }
        }
        public void abastecer(int cantidad)
        {
            if(cantidad>0)
            {
                existencias += cantidad;
               
            }
            else
            {
                Console.WriteLine("cantidad no valida");
            }
            
        }
        public void mostrarResultados()
        {
            Console.WriteLine("nombre del producto: "+nombre+"\n"+"presio del producto: "+precio+"\n"+"existencias: "+existencias);
        }

    }
}
