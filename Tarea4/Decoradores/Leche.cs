using app.Modelos;

namespace app.Decoradores;
public class Leche : ProductoDecorator {
    public Leche(Producto producto) : base(producto) {}
    public override string Descripcion => this.producto.Descripcion + ", con leche";
    public override double Precio => this.producto.Precio + 500;
}
