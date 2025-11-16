# Tarea 4 - Simulación de Cafetería

## Estructura del Proyecto

- `Modelos/`: Clases base del dominio (Producto, Bebida, Alimento, Pedido, Cliente)
- `Decoradores/`: Decoradores para personalización de productos (Leche, Canela, Crema, RellenoChocolate, ProductoDecorator)
- `Patrones/`: Interfaces y clases de patrones de diseño (IObserver, IObservable, SistemaPedidos, IPreparador)
- `Roles/`: Clases de roles (Barista, Pastelero)
- `main.cs`: Punto de entrada y simulación del flujo de pedidos

## Patrones de Diseño Utilizados

### 1. Decorator

Permite agregar ingredientes y extras a bebidas y alimentos de forma flexible y escalable, cumpliendo el requerimiento de personalización de productos.

### 2. Observer

Permite notificar automáticamente a los clientes cuando sus pedidos están listos, desacoplando la lógica de notificación del flujo principal de preparación.

## Buenas Prácticas

- Separación de responsabilidades por carpetas y namespaces.
- Uso de interfaces para facilitar la extensibilidad y el desacoplamiento.

## Ejecución

1. Compila el proyecto con:

   ```pwsh
   csc -out:Cafeteria.exe main.cs Modelos/*.cs Decoradores/*.cs Patrones/*.cs Roles/*.cs
   ```

2. Ejecuta la simulación:

   ```pwsh
   ./Cafeteria.exe
   ```

## Decisiones Importantes

- Se usaron carpetas específicas para cada tipo de clase para facilitar el mantenimiento y la escalabilidad.
- Los patrones elegidos cumplen con los requerimientos de personalización y notificación del sistema.
