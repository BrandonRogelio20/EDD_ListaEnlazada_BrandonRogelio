
using EDD_ListaEnlazada;

MiListaEnlazada lista = new MiListaEnlazada();
int opcion = 0;

do
{
    Console.Clear();
    Console.WriteLine("=== MENÚ LISTA ENLAZADA SIMPLE ===");
    Console.WriteLine($"Elementos actuales: {lista.Cantidad}");
    Console.WriteLine("1. Agregar");
    Console.WriteLine("2. Insertar");
    Console.WriteLine("3. Eliminar");
    Console.WriteLine("4. Cambiar");
    Console.WriteLine("5. Mostrar Lista");
    Console.WriteLine("6. Llenar Aleatoriamente");
    Console.WriteLine("7. Obtener Pares");
    Console.WriteLine("8. Obtener Primos");
    Console.WriteLine("9. Búsqueda Secuencial");
    Console.WriteLine("10. Búsqueda Mejorada");
    Console.WriteLine("11. Buscar Todos");
    Console.WriteLine("12. Ordenamiento Burbuja");
    Console.WriteLine("13. Ordenamiento Selección");
    Console.WriteLine("14. Ordenamiento Inserción");
    Console.WriteLine("15. Salir");
    Console.Write("Selecciona una opción: ");

    if (!int.TryParse(Console.ReadLine(), out opcion))
    {
        Console.WriteLine("Por favor ingresa un número válido.");
        Console.ReadKey();
        continue;
    }

    switch (opcion)
    {
        case 1:
            Console.Write("Ingresa el número entero a agregar: ");
            if (int.TryParse(Console.ReadLine(), out int datoAgregar))
            {
                lista.Agregar(datoAgregar);
                Console.WriteLine("Elemento agregado al final.");
            }
            break;

        case 2:
            Console.Write("Ingresa el número a insertar: ");
            int.TryParse(Console.ReadLine(), out int datoInsertar);
            Console.Write($"Ingresa la posición (0 a {lista.Cantidad}): ");
            int.TryParse(Console.ReadLine(), out int posInsertar);

            if (lista.Insertar(datoInsertar, posInsertar))
                Console.WriteLine("Elemento insertado correctamente.");
            else
                Console.WriteLine("Posición inválida.");
            break;

        case 3:
            Console.WriteLine("¿Cómo deseas eliminar? (1 = Por Posición, 2 = Por Valor): ");
            string? tipoElim = Console.ReadLine();
            if (tipoElim == "1")
            {
                Console.Write($"Ingresa la posición a eliminar (0 a {lista.Cantidad - 1}): ");
                int.TryParse(Console.ReadLine(), out int posElim);
                Console.WriteLine(lista.EliminarPorPosicion(posElim) ? "Eliminado." : "Posición inválida.");
            }
            else if (tipoElim == "2")
            {
                Console.Write("Ingresa el valor a eliminar: ");
                int.TryParse(Console.ReadLine(), out int valElim);
                Console.WriteLine(lista.EliminarPorValor(valElim) ? "Eliminado." : "Valor no encontrado.");
            }
            break;

        case 4:
            Console.Write($"Ingresa la posición a modificar (0 a {lista.Cantidad - 1}): ");
            int.TryParse(Console.ReadLine(), out int posCambiar);
            Console.Write("Ingresa el nuevo valor: ");
            int.TryParse(Console.ReadLine(), out int nuevoVal);

            Console.WriteLine(lista.Cambiar(posCambiar, nuevoVal) ? "Valor actualizado." : "Posición inválida.");
            break;

        case 5:
            Console.WriteLine("\nContenido de la lista:");
            Console.WriteLine(lista.ToString());
            break;

        case 6:
            Console.Write("¿Cuántos elementos aleatorios deseas generar?: ");
            if (int.TryParse(Console.ReadLine(), out int cantLlenar) && cantLlenar > 0)
            {
                lista.Llenar(cantLlenar);
                Console.WriteLine($"Se agregaron {cantLlenar} elementos aleatorios.");
            }
            break;

        case 7:
        case 8:
        case 9:
        case 10:
        case 11:
        case 12:
        case 13:
        case 14:
            Console.WriteLine("Funcionalidad en desarrollo (próximos commits)...");
            break;

        case 15:
            Console.WriteLine("Saliendo del programa...");
            break;

        default:
            Console.WriteLine("Opción no válida.");
            break;
    }

    if (opcion != 15)
    {
        Console.WriteLine("\nPresiona cualquier tecla para continuar...");
        Console.ReadKey();
    }

} while (opcion != 15);