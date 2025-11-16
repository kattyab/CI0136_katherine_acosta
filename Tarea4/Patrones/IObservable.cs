namespace app.Patrones;
public interface IObservable {
    void Registrar(IObserver observer);
    void NotificarTodos(string mensaje);
}
