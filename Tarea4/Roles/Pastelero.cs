using app.Modelos;
using app.Patrones;

namespace app.Roles;
public class Pastelero : IPreparador {
    public void Preparar(Pedido pedido) {
        Console.WriteLine($"[Pastelero]: Preparo alimento: {pedido.Producto.Descripcion}");
    }
}
