using app.Modelos;
using app.Patrones;

namespace app.Roles;
public class Barista : IPreparador {
    public void Preparar(Pedido pedido) {
        Console.WriteLine($"[Barista]: Preparo bebida: {pedido.Producto.Descripcion}");
    }
}
