using System;  

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Tienda Escolar");
        Console.WriteLine("");
        Console.Write("Ingrese el código del producto 1: ");
        int codigo1 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el nombre del producto 1 (ejemplo: refresco, lapicero, gomucho): ");
        string nombre1 = Console.ReadLine();

        Console.Write("Ingrese el precio del producto 1: ");
        double precio1 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese la cantidad de producto 1: ");
        int existencia1 = int.Parse(Console.ReadLine());

        Producto producto1 = new Producto(codigo1, nombre1, precio1, existencia1);
        producto1.mostrarInformacion();
        producto1.vender(existencia1);
        producto1.reabastecer(existencia1);
        producto1.mostrarInformacion();

        Console.WriteLine("");
        Console.Write("Ingrese el código del producto 2: ");
        int codigo2 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el nombre del producto 2 (ejemplo: refresco, lapicero, gomucho): ");
        string nombre2 = Console.ReadLine();

        Console.Write("Ingrese el precio del producto 2: ");
        double precio2 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese la cantidad de producto: ");
        int existencia2 = int.Parse(Console.ReadLine());

        Producto producto2 = new Producto(codigo2, nombre2, precio2, existencia2);
        producto2.mostrarInformacion();
        producto2.vender(existencia2);
        producto2.reabastecer(existencia2);
        producto2.mostrarInformacion();

        Console.WriteLine("");
        Console.Write("Ingrese el código del producto 3: ");
        int codigo3 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el nombre del producto 3 (ejemplo: refresco, lapicero, gomucho): ");
        string nombre3 = Console.ReadLine();

        Console.Write("Ingrese el precio del producto 3: ");
        double precio3 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese la cantidad de producto 3: ");
        int existencia3 = int.Parse(Console.ReadLine());

        Producto producto3 = new Producto(codigo3, nombre3, precio3, existencia3);
        producto3.mostrarInformacion();
        producto3.vender(existencia3);
        producto3.reabastecer(existencia3);
        producto3.mostrarInformacion();
    }
}
