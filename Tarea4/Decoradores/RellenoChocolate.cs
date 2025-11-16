using app.Modelos;

namespace app.Decoradores;
public class RellenoChocolate : ProductoDecorator {
    public RellenoChocolate(Producto producto) : base(producto) {}
    public override string Descripcion => this.producto.Descripcion + ", con relleno de chocolate";
    public override double Precio => this.producto.Precio + 600;
}
