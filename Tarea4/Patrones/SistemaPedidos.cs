namespace app.Patrones;

public class SistemaPedidos : IObservable {
    private List<IObserver> observers = [];
    public void Registrar(IObserver observer) {
        this.observers.Add(observer);
    }
    public void NotificarTodos(string mensaje) {
        foreach (var obs in this.observers) {
            obs.Notificar(mensaje);
        }
    }
}
