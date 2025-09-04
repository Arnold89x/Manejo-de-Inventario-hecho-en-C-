public class Inventario
{
    List<Producto> productos = new List<Producto>();

    public void AgregarProducto(int id, string nombreProducto, int cantidad, double precio)
    {
        Producto noRepeticion = productos.Find(verficacion => verficacion.Nombre == nombreProducto);

        if (noRepeticion == null)
        {
            productos.Add(new Producto(id, nombreProducto, cantidad, precio));
            Console.WriteLine("Producto Agregado correctamente");
        }
        else
        {
            Console.WriteLine("Producto repetido, no agregado");
        }
    }

    public void MostrarLista()
    {
        foreach (var producto in productos)
        {
            Console.WriteLine("Id: " + producto.Id + " Nombre: " + producto.Nombre + " Cantidad: " + producto.Cantidad + " Precio: " + producto.Precio);
        }
    }

    public void EliminarId(int idEliminar)
    {
        Producto productoAEliminar = productos.Find(verificacion => verificacion.Id == idEliminar);

        if (productoAEliminar != null)
        {
            productos.Remove(productoAEliminar);
            Console.WriteLine("Producto eliminado correctamente");
        }
        else
        {
            Console.WriteLine("No se encontró ningún producto con ID " + idEliminar);
        }
    }

    public void ActualizarStock(int idActualizar, int cantidadActualizar, double precioActualizar)
    {
        Producto productoAActualizar = productos.Find(verificacion => verificacion.Id == idActualizar);

        if (productoAActualizar != null)
        {
            productoAActualizar.Cantidad = cantidadActualizar;
            productoAActualizar.Precio = precioActualizar;

            Console.WriteLine("Producto actualizado correctamente");
        }
        else
        {
            Console.WriteLine("No se encontró ningún producto con ID " + idActualizar);
        }
    }
}