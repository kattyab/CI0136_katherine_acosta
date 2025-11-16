using app.Modelos;

namespace app.Decoradores;
public class Crema : ProductoDecorator {
    public Crema(Producto producto) : base(producto) {}
    public override string Descripcion => this.producto.Descripcion + ", con crema";
    public override double Precio => this.producto.Precio + 400;
}
