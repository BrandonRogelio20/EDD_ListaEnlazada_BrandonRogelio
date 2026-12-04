using System.Text;

namespace EDD_ListaEnlazada
{
    public class MiListaEnlazada
    {
        private Nodo? _inicio;
        private Nodo? _fin;
        private int _cantidad;

        public bool EstaVacia => _inicio == null;
        public int Cantidad => _cantidad;

        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }

        // 1. Agregar al final de la lista (O(1))
        public void Agregar(int dato)
        {
            Nodo nuevo = new Nodo(dato);

            if (EstaVacia)
            {
                _inicio = nuevo;
                _fin = nuevo;
            }
            else
            {
                _fin!.Siguiente = nuevo;
                _fin = nuevo;
            }
            _cantidad++;
        }

        // 2. Insertar en una posición específica (base 0)
        public bool Insertar(int dato, int posicion)
        {
            if (posicion < 0 || posicion > _cantidad)
                return false;

            if (posicion == 0)
            {
                Nodo nuevo = new Nodo(dato);
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;
                if (_fin == null)
                    _fin = nuevo;
                _cantidad++;
                return true;
            }

            if (posicion == _cantidad)
            {
                Agregar(dato);
                return true;
            }

            Nodo actual = _inicio!;
            for (int i = 0; i < posicion - 1; i++)
            {
                actual = actual.Siguiente!;
            }

            Nodo nodoInsertar = new Nodo(dato);
            nodoInsertar.Siguiente = actual.Siguiente;
            actual.Siguiente = nodoInsertar;
            _cantidad++;
            return true;
        }

        // 3A. Eliminar por posición (base 0)
        public bool EliminarPorPosicion(int posicion)
        {
            if (EstaVacia || posicion < 0 || posicion >= _cantidad)
                return false;

            if (posicion == 0)
            {
                _inicio = _inicio!.Siguiente;
                if (_inicio == null)
                    _fin = null;
                _cantidad--;
                return true;
            }

            Nodo actual = _inicio!;
            for (int i = 0; i < posicion - 1; i++)
            {
                actual = actual.Siguiente!;
            }

            actual.Siguiente = actual.Siguiente!.Siguiente;
            if (actual.Siguiente == null)
                _fin = actual;

            _cantidad--;
            return true;
        }

        // 3B. Eliminar por valor (elimina la primera aparición)
        public bool EliminarPorValor(int valor)
        {
            if (EstaVacia)
                return false;

            if (_inicio!.Dato == valor)
            {
                _inicio = _inicio.Siguiente;
                if (_inicio == null)
                    _fin = null;
                _cantidad--;
                return true;
            }

            Nodo actual = _inicio;
            while (actual.Siguiente != null && actual.Siguiente.Dato != valor)
            {
                actual = actual.Siguiente;
            }

            if (actual.Siguiente == null)
                return false;

            actual.Siguiente = actual.Siguiente.Siguiente;
            if (actual.Siguiente == null)
                _fin = actual;

            _cantidad--;
            return true;
        }

        // 4. Cambiar el valor en una posición determinada
        public bool Cambiar(int posicion, int nuevoValor)
        {
            if (EstaVacia || posicion < 0 || posicion >= _cantidad)
                return false;

            Nodo actual = _inicio!;
            for (int i = 0; i < posicion; i++)
            {
                actual = actual.Siguiente!;
            }

            actual.Dato = nuevoValor;
            return true;
        }

        // 5. Llenar automáticamente con valores aleatorios
        public void Llenar(int cantidadElementos, int min = 1, int max = 100000)
        {
            Random rnd = new Random();
            for (int i = 0; i < cantidadElementos; i++)
            {
                Agregar(rnd.Next(min, max + 1));
            }
        }

        // 6. Mostrar el contenido completo de la lista
        public override string ToString()
        {
            if (EstaVacia)
                return "La lista está vacía.";

            StringBuilder sb = new StringBuilder();
            Nodo? actual = _inicio;

            while (actual != null)
            {
                sb.Append(actual.Dato);
                if (actual.Siguiente != null)
                    sb.Append(" -> ");
                actual = actual.Siguiente;
            }

            return sb.ToString();
        }

        // 7. Determina si un número es par
        public bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }

        // 8. Determina si un número es primo (optimizado hasta raíz cuadrada)
        public bool EsPrimo(int numero)
        {
            if (numero <= 1) return false;
            if (numero == 2) return true;
            if (numero % 2 == 0) return false;

            for (int i = 3; i * i <= numero; i += 2)
            {
                if (numero % i == 0)
                    return false;
            }
            return true;
        }

        // 9. Devuelve todos los números pares en una nueva lista enlazada
        public MiListaEnlazada ObtenerPares()
        {
            MiListaEnlazada pares = new MiListaEnlazada();
            Nodo? actual = _inicio;

            while (actual != null)
            {
                if (EsPar(actual.Dato))
                    pares.Agregar(actual.Dato);

                actual = actual.Siguiente;
            }
            return pares;
        }

        // 10. Devuelve todos los números primos en una nueva lista enlazada
        public MiListaEnlazada ObtenerPrimos()
        {
            MiListaEnlazada primos = new MiListaEnlazada();
            Nodo? actual = _inicio;

            while (actual != null)
            {
                if (EsPrimo(actual.Dato))
                    primos.Agregar(actual.Dato);

                actual = actual.Siguiente;
            }
            return primos;
        }
        // 11. Búsqueda secuencial tradicional (devuelve la posición base 0 o -1 si no existe)
        public int BusquedaSecuencial(int valor)
        {
            Nodo? actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                    return posicion;

                actual = actual.Siguiente;
                posicion++;
            }
            return -1;
        }

        // 12. Búsqueda secuencial mejorada (asume lista ordenada; detiene al encontrar un dato mayor)
        public int BusquedaMejorada(int valor)
        {
            Nodo? actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                    return posicion;

                if (actual.Dato > valor)
                    return -1; // Corte temprano: si ya pasamos el valor, no está más adelante

                actual = actual.Siguiente;
                posicion++;
            }
            return -1;
        }

        // 13. Buscar todas las apariciones de un valor y devolver sus posiciones en una nueva lista
        public MiListaEnlazada BuscarTodos(int valor)
        {
            MiListaEnlazada posiciones = new MiListaEnlazada();
            Nodo? actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                    posiciones.Agregar(posicion);

                actual = actual.Siguiente;
                posicion++;
            }
            return posiciones;
        }
        // 14. Ordenamiento Burbuja (Bubble Sort) ascendente sobre la lista enlazada
        public void OrdenarBurbuja()
        {
            if (_cantidad < 2) return;

            bool huboIntercambio;
            Nodo? limite = null;

            do
            {
                huboIntercambio = false;
                Nodo actual = _inicio!;

                while (actual.Siguiente != limite)
                {
                    if (actual.Dato > actual.Siguiente!.Dato)
                    {
                        int temp = actual.Dato;
                        actual.Dato = actual.Siguiente.Dato;
                        actual.Siguiente.Dato = temp;
                        huboIntercambio = true;
                    }
                    actual = actual.Siguiente;
                }
                limite = actual;
            } while (huboIntercambio);
        }

        // 15. Ordenamiento por Selección (Selection Sort) ascendente sobre la lista enlazada
        public void OrdenarSeleccion()
        {
            if (_cantidad < 2) return;

            Nodo? actual = _inicio;

            while (actual != null)
            {
                Nodo minimo = actual;
                Nodo? explorador = actual.Siguiente;

                while (explorador != null)
                {
                    if (explorador.Dato < minimo.Dato)
                    {
                        minimo = explorador;
                    }
                    explorador = explorador.Siguiente;
                }

                if (minimo != actual)
                {
                    int temp = actual.Dato;
                    actual.Dato = minimo.Dato;
                    minimo.Dato = temp;
                }

                actual = actual.Siguiente;
            }
        }

        // 16. Ordenamiento por Inserción (Insertion Sort) reconstruyendo enlaces de nodos
        public void OrdenarInsercion()
        {
            if (_cantidad < 2) return;

            Nodo? listaOrdenada = null;
            Nodo? actual = _inicio;

            while (actual != null)
            {
                Nodo? siguiente = actual.Siguiente;

                if (listaOrdenada == null || actual.Dato < listaOrdenada.Dato)
                {
                    actual.Siguiente = listaOrdenada;
                    listaOrdenada = actual;
                }
                else
                {
                    Nodo explorador = listaOrdenada;
                    while (explorador.Siguiente != null && explorador.Siguiente.Dato <= actual.Dato)
                    {
                        explorador = explorador.Siguiente;
                    }
                    actual.Siguiente = explorador.Siguiente;
                    explorador.Siguiente = actual;
                }

                actual = siguiente;
            }

            _inicio = listaOrdenada;

            // Actualizar referencia _fin al último nodo
            Nodo? tempFin = _inicio;
            while (tempFin != null && tempFin.Siguiente != null)
            {
                tempFin = tempFin.Siguiente;
            }
            _fin = tempFin;
        }



















    }
}