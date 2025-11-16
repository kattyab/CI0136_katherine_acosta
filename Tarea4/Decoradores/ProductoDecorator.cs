using app.Modelos;

namespace app.Decoradores;
public abstract class ProductoDecorator : Producto {
    protected Producto producto;
    public ProductoDecorator(Producto producto) {
        this.producto = producto;
    }
}
