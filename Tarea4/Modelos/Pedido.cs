namespace app.Modelos;
public class Pedido {
    public Cliente Cliente { get; }
    public Producto Producto { get; }
    public Pedido(Cliente cliente, Producto producto) {
        this.Cliente = cliente;
        this.Producto = producto;
    }
}
