namespace app.Modelos;
public class Bebida : Producto {
    private string descripcion;
    private double precio;
    public Bebida(string descripcion, double precio) {
        this.descripcion = descripcion;
        this.precio = precio;
    }
    public override string Descripcion => this.descripcion;
    public override double Precio => this.precio;
}
