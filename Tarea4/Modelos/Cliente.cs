using app.Patrones;

namespace app.Modelos;
public class Cliente : IObserver {
    public string Nombre { get; }
    public Cliente(string nombre) {
        this.Nombre = nombre;
    }
    public void Notificar(string mensaje) {
        Console.WriteLine($"[Sistema]: {this.Nombre}, {mensaje}");
    }
}
