using EDD_ListaEnlazada;

MiListaEnlazada lista = new MiListaEnlazada();
int opcion = 0;

while (opcion != 15)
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
                Console.WriteLine("Elemento agregado correctamente.");
            }
            else
            {
                Console.WriteLine("Entrada inválida. Ingresa un solo número entero.");
            }
            break;

        case 2:
            Console.Write("Ingresa el número entero a insertar: ");
            bool validoDato = int.TryParse(Console.ReadLine(), out int datoInsertar);
            Console.Write($"Ingresa la posición (0 a {lista.Cantidad}): ");
            bool validoPos = int.TryParse(Console.ReadLine(), out int posInsertar);

            if (validoDato && validoPos && lista.Insertar(datoInsertar, posInsertar))
                Console.WriteLine("Elemento insertado correctamente.");
            else
                Console.WriteLine("Error: Datos o posición fuera de rango.");
            break;

        case 3:
            if (lista.EstaVacia)
            {
                Console.WriteLine("La lista está vacía.");
                break;
            }
            Console.WriteLine("1. Eliminar por posición");
            Console.WriteLine("2. Eliminar por valor");
            Console.Write("Elige método: ");
            string? subOpcion = Console.ReadLine();

            if (subOpcion == "1")
            {
                Console.Write($"Ingresa la posición (0 a {lista.Cantidad - 1}): ");
                if (int.TryParse(Console.ReadLine(), out int posEliminar) && lista.EliminarPorPosicion(posEliminar))
                    Console.WriteLine("Nodo eliminado correctamente.");
                else
                    Console.WriteLine("Posición inválida.");
            }
            else if (subOpcion == "2")
            {
                Console.Write("Ingresa el valor a eliminar: ");
                if (int.TryParse(Console.ReadLine(), out int valEliminar) && lista.EliminarPorValor(valEliminar))
                    Console.WriteLine("Valor eliminado correctamente.");
                else
                    Console.WriteLine("El valor no se encontró en la lista.");
            }
            else
            {
                Console.WriteLine("Opción no válida.");
            }
            break;

        case 4:
            if (lista.EstaVacia)
            {
                Console.WriteLine("La lista está vacía.");
                break;
            }
            Console.Write($"Ingresa la posición a modificar (0 a {lista.Cantidad - 1}): ");
            bool vPos = int.TryParse(Console.ReadLine(), out int posCambiar);
            Console.Write("Ingresa el nuevo valor entero: ");
            bool vVal = int.TryParse(Console.ReadLine(), out int nuevoVal);

            if (vPos && vVal && lista.Cambiar(posCambiar, nuevoVal))
                Console.WriteLine("Valor actualizado correctamente.");
            else
                Console.WriteLine("Posición o valor inválido.");
            break;

        case 5:
            Console.WriteLine("\nContenido de la lista:");
            Console.WriteLine(lista.ToString());
            break;

        case 6:
            Console.Write("¿Cuántos elementos aleatorios deseas generar?: ");
            if (int.TryParse(Console.ReadLine(), out int cantAleatorios) && cantAleatorios > 0)
            {
                lista.Llenar(cantAleatorios);
                Console.WriteLine($"Se agregaron {cantAleatorios} elementos aleatorios.");
            }
            else
            {
                Console.WriteLine("Cantidad inválida.");
            }
            break;

        case 7:
            MiListaEnlazada listaPares = lista.ObtenerPares();
            Console.WriteLine($"\nNúmeros pares encontrados ({listaPares.Cantidad}):");
            Console.WriteLine(listaPares.ToString());
            break;

        case 8:
            MiListaEnlazada listaPrimos = lista.ObtenerPrimos();
            Console.WriteLine($"\nNúmeros primos encontrados ({listaPrimos.Cantidad}):");
            Console.WriteLine(listaPrimos.ToString());
            break;

        case 9:
            Console.Write("Ingresa el valor a buscar (Secuencial): ");
            if (int.TryParse(Console.ReadLine(), out int valSec))
            {
                int posSec = lista.BusquedaSecuencial(valSec);
                if (posSec != -1)
                    Console.WriteLine($"Valor encontrado en la posición: {posSec}");
                else
                    Console.WriteLine("El valor no se encuentra en la lista.");
            }
            else
            {
                Console.WriteLine("Entrada inválida.");
            }
            break;
        case 10:
            Console.WriteLine("Nota: La búsqueda mejorada requiere que la lista esté ordenada ascendentemente.");
            Console.Write("Ingresa el valor a buscar (Mejorada): ");
            if (int.TryParse(Console.ReadLine(), out int valMej))
            {
                int posMej = lista.BusquedaMejorada(valMej);
                if (posMej != -1)
                    Console.WriteLine($"Valor encontrado en la posición: {posMej}");
                else
                    Console.WriteLine("El valor no se encuentra en la lista (o se detuvo por corte temprano).");
            }
            else
            {
                Console.WriteLine("Entrada inválida.");
            }
            break;
        case 11:
            Console.Write("Ingresa el valor para buscar todas sus apariciones: ");
            if (int.TryParse(Console.ReadLine(), out int valTodos))
            {
                MiListaEnlazada posiciones = lista.BuscarTodos(valTodos);
                if (!posiciones.EstaVacia)
                {
                    Console.WriteLine($"El valor {valTodos} aparece {posiciones.Cantidad} veces en las posiciones:");
                    Console.WriteLine(posiciones.ToString());
                }
                else
                {
                    Console.WriteLine($"El valor {valTodos} no aparece en la lista.");
                }
            }
            else
            {
                Console.WriteLine("Entrada inválida.");
            }
            break;

        case 12:
            if (lista.Cantidad < 2)
            {
                Console.WriteLine("Se necesitan al menos 2 elementos para ordenar.");
                break;
            }
            lista.OrdenarBurbuja();
            Console.WriteLine("Lista ordenada con Burbuja correctamente:");
            Console.WriteLine(lista.ToString());
            break;

        case 13:
            if (lista.Cantidad < 2)
            {
                Console.WriteLine("Se necesitan al menos 2 elementos para ordenar.");
                break;
            }
            lista.OrdenarSeleccion();
            Console.WriteLine("Lista ordenada por Selección correctamente:");
            Console.WriteLine(lista.ToString());
            break;

        case 14:
            if (lista.Cantidad < 2)
            {
                Console.WriteLine("Se necesitan al menos 2 elementos para ordenar.");
                break;
            }
            lista.OrdenarInsercion();
            Console.WriteLine("Lista ordenada por Inserción correctamente:");
            Console.WriteLine(lista.ToString());
            break;


        case 15:
            Console.WriteLine("Saliendo del programa...");
            break;

        default:
            Console.WriteLine("Opción fuera de rango (1-15).");
            break;
    }

    if (opcion != 15)
    {
        Console.WriteLine("\nPresiona cualquier tecla para continuar...");
        Console.ReadKey();
    }
}