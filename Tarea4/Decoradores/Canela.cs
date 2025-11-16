using app.Modelos;

namespace app.Decoradores;
public class Canela : ProductoDecorator {
    public Canela(Producto producto) : base(producto) {}
    public override string Descripcion => this.producto.Descripcion + ", con canela";
    public override double Precio => this.producto.Precio + 300;
}
