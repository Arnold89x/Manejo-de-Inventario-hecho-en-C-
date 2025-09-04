using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        bool loop = true;
        int id = 1;
        Inventario inventario = new Inventario();

        while (loop)
        {
            Console.WriteLine("__________________________________________________");
            Console.WriteLine("Escoja una opción del siguiente menú:");
            Console.WriteLine("1) Agregar producto");
            Console.WriteLine("2) Actualizar stock");
            Console.WriteLine("3) Ver todos los productos");
            Console.WriteLine("4) Eliminar producto");
            Console.WriteLine("5) Salir");
            Console.WriteLine("__________________________________________________");

            int decision = int.Parse(Console.ReadLine());

            switch (decision)
            {
                case 1:
                    Console.WriteLine("Ingrese el nombre");
                    string nombreProducto = Console.ReadLine();

                    Console.WriteLine("Ingrese la cantidad");
                    int cantidadProducto = int.Parse(Console.ReadLine());

                    Console.WriteLine("Ingrese el precio");
                    double precioProducto = double.Parse(Console.ReadLine());

                    // Crea producto y agrégalo al inventario
                    Producto producto = new Producto(id, nombreProducto, cantidadProducto, precioProducto);
                    inventario.AgregarProducto(id, nombreProducto, cantidadProducto, precioProducto);
                    id++;

                    break;

                case 2:
                    inventario.MostrarLista();

                    Console.WriteLine("Ingrese el id que desea actualizar el stock");
                    int idActualizar = int.Parse(Console.ReadLine());

                    Console.WriteLine("Ingrese la cantidad a la que desea actualizar");
                    int cantidadActualizar = int.Parse(Console.ReadLine());

                    Console.WriteLine("Ingrese el precio al que desea actualizar");
                    double precioActualizar = double.Parse(Console.ReadLine());

                    inventario.ActualizarStock(idActualizar, cantidadActualizar, precioActualizar);
                    break;

                case 3:
                    inventario.MostrarLista();
                    break;

                case 4:
                    inventario.MostrarLista();

                    Console.WriteLine("__________________________________________________");
                    Console.WriteLine("Ingrese el id que desea eliminar");
                    int idEliminar = int.Parse(Console.ReadLine());

                    inventario.EliminarId(idEliminar);
                    break;

                case 5:
                    Console.WriteLine("Muchas gracias!!!");
                    loop = false;
                    break;

                default:
                    Console.WriteLine("Entrada incorrecta, vuelve a intentarlo");
                    break;
            }
        }
    }
}