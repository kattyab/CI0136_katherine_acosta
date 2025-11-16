using app.Decoradores;
using app.Modelos;
using app.Patrones;
using app.Roles;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Simulacion de Cafeteria ===");
        Console.WriteLine();

        // Crear sistema de pedidos y roles
        SistemaPedidos sistema = new();
        Barista barista = new();
        Pastelero pastelero = new();

        // Crear clientes
        Cliente ana = new("Ana");
        Cliente carlos = new("Carlos");
        sistema.Registrar(ana);
        sistema.Registrar(carlos);

        // Pedidos de Ana
        Console.WriteLine("Cliente: Ana");
        Bebida cafe = new("Cafe", 1200);
        Leche cafeConLeche = new(cafe);
        Canela cafeConLecheCanela = new(cafeConLeche);
        Console.WriteLine("Ordena un cafe con leche y canela");
        Alimento croissant = new("Croissant", 1500);
        RellenoChocolate croissantChocolate = new(croissant);
        Console.WriteLine("Ordena un croissant con relleno de chocolate");

        Console.WriteLine();

        // Pedidos de Carlos
        Console.WriteLine("Cliente: Carlos");
        Bebida teVerde = new("Te verde", 1000);
        Console.WriteLine("Ordena un te verde");
        Bebida cafeDoble = new("Cafe doble espresso", 1800);
        Crema cafeDobleCrema = new(cafeDoble);
        Console.WriteLine("Ordena un cafe doble espresso con crema");

        Console.WriteLine();

        // Preparar pedidos
        var pedidos = new[] {
            new Pedido(ana, cafeConLecheCanela),
            new Pedido(ana, croissantChocolate),
            new Pedido(carlos, teVerde),
            new Pedido(carlos, cafeDobleCrema)
        };

        foreach (var pedido in pedidos)
        {
            if (pedido.Producto is Bebida || pedido.Producto is ProductoDecorator && pedido.Producto is Leche || pedido.Producto is Canela || pedido.Producto is Crema)
            {
                barista.Preparar(pedido);
            }
            else
            {
                pastelero.Preparar(pedido);
            }
            sistema.NotificarTodos($"Su pedido de {pedido.Producto.Descripcion} está listo.");
        }

        Console.WriteLine("[Sistema]: Se notifican los clientes cuando sus pedidos estan listos.");
    }
}
