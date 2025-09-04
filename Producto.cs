public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public int Cantidad { get; set; }
    public double Precio { get; set; }

    public Producto(int id, string nombre, int cantidad, double precio)
    {
        Id = id;
        Nombre = nombre;
        Cantidad = cantidad;
        Precio = precio;
    }
}