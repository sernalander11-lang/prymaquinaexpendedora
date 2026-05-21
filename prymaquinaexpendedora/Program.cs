using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prymaquinaexpendedora
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ///¿Por qué elegiste esos tipos de datos específicos para el precio y el inventario?=los eligi por que se me isieron correctos como el decimal para presio ya que es dinero y decimal es mas presiso,el int para el inventario por que se manejan numeros enteros como una cocacola  o dos jarritos son numeros enteros
            ///¿Cómo aplicaste el encapsulamiento para evitar que el menú principal altere el inventario de un producto directamente sin pasar por las reglas de validación?=yo utilice atrivutos privados 


            producto jarritos = new producto("jarrito",12,27);
            producto cocacola = new producto("cocacola",17,37);
            producto pepsi = new producto("pepsi", 18, 29);
            producto sabritas = new producto("sabritas", 13, 25);
            producto doritos = new producto("doritos", 17,10);
            producto packetazo = new producto("packetazo", 20, 15);
            producto gamesas = new producto("galletas gamesas",12,10);

           

            int opcion;
            do
            {
               
                Console.WriteLine("(1) menu");
                Console.WriteLine("(2) comprar");
                Console.WriteLine("(3) abastecer");
                Console.WriteLine("(4) salir");
                opcion= int.Parse(Console.ReadLine());
                switch(opcion)
                {
                    case 1:
                    {
                            jarritos.mostrarResultados();
                            cocacola.mostrarResultados();
                            pepsi.mostrarResultados();
                            sabritas.mostrarResultados();
                            doritos.mostrarResultados();
                            packetazo.mostrarResultados();
                            gamesas.mostrarResultados();

                    }  break;
                    case 2:
                    {
                            Console.WriteLine("(1) jarritos\n"+"(2)cocacola\n"+"(3)pepsi\n"+"(4)sabritas\n"+"(5)doritos\n"+"(6)packetazo\n"+"(7)gamesas");
                            int producto;
                                producto = int.Parse(Console.ReadLine());
                            Console.WriteLine("cantidad que desea llevarse");
                            int cantidad;
                            cantidad = int.Parse(Console.ReadLine());
                            switch(producto)
                            {

                                case 1:
                                {
                                        jarritos.comprar(cantidad);
                                        break;
                                }
                                case 2:
                                {
                                        cocacola.comprar(cantidad);
                                        break;
                                }
                                case 3:
                                {
                                        pepsi.comprar(cantidad);
                                        break;
                                }
                                case 4:
                                {
                                    sabritas.comprar(cantidad);
                                    break;
                                }
                                case 5:
                                {
                                    doritos.comprar(cantidad);
                                    break;
                                }
                                case 6:
                                {
                                    packetazo.comprar(cantidad);
                                    break;
                                }
                                case 7:
                                {
                                    gamesas.comprar(cantidad);
                                    break;
                                }

                            }

                            Console.WriteLine("PRESIONE CUALQUIER TECLA PARA CONTINUAR");
                            Console.ReadKey();
                            Console.Clear();
                    } break;
                    case 3:
                    {
                            Console.WriteLine("ingrese la opcion del producto que dese reabasteser");
                            Console.WriteLine("(1) jarritos\n" + "(2)cocacola\n" + "(3)pepsi\n" + "(4)sabritas\n" + "(5)doritos\n" + "(6)packetazo\n" + "(7)gamesas");
                            int producto;
                            producto = int.Parse(Console.ReadLine());
                            Console.WriteLine("cantidad");
                            int cantidad;
                            cantidad = int.Parse(Console.ReadLine());
                            switch (producto)
                            {

                                case 1:
                                {
                                    jarritos.abastecer(cantidad);
                                    break;
                                }
                                case 2:
                                {
                                    cocacola.abastecer(cantidad);
                                    break;
                                }
                                case 3:
                                {
                                    pepsi.abastecer(cantidad);
                                    break;
                                }
                                case 4:
                                {
                                    sabritas.abastecer(cantidad);
                                    break;
                                }
                                case 5:
                                {
                                    doritos.abastecer(cantidad);
                                    break;
                                }
                                case 6:
                                {
                                    packetazo.abastecer(cantidad);
                                    break;
                                }
                                case 7:
                                {
                                    gamesas.abastecer(cantidad);
                                    break;
                                }

                            }



                    }break;
                    case 4:
                    {
                            Console.WriteLine("usted esta saliendo. Muchas grasias por usar la maquina expendedora");
                    }break;
                        


                }
            }
            while (opcion != 4);

        }
    }
}
