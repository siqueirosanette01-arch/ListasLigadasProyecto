using ListasDoblesCirculares;

namespace ListasDoblesCirculares
{
    internal class Nodo
    {
        public string Valor { get; set; }
        public Nodo? Siguiente { get; set; }
        public Nodo? Anterior { get; set; }

        public Nodo(string valor)
        {
            Valor = valor;
            Siguiente = null;
            Anterior = null;
        }
    }
}

namespace ListasDoblesCirculares
{
    internal class ListaDoblementeLigadaCircular
    {
        private Nodo? _nodoInicial;

        public ListaDoblementeLigadaCircular()
        {
            _nodoInicial = null;
        }

        public void Agregar(string valor)
        {
            Nodo nuevo = new Nodo(valor);

            if (_nodoInicial == null)
            {
                _nodoInicial = nuevo;
                nuevo.Siguiente = nuevo;
                nuevo.Anterior = nuevo;
            }
            else
            {
                Nodo ultimo = _nodoInicial.Anterior!;

                ultimo.Siguiente = nuevo;
                nuevo.Anterior = ultimo;

                nuevo.Siguiente = _nodoInicial;
                _nodoInicial.Anterior = nuevo;
            }
        }

        public Nodo? Buscar(string valor)
        {
            if (_nodoInicial == null)
                return null;

            Nodo actual = _nodoInicial;

            do
            {
                if (actual.Valor == valor)
                    return actual;

                actual = actual.Siguiente!;
            }
            while (actual != _nodoInicial);

            return null;
        }

        public void Eliminar(string valor)
        {
            Nodo? encontrado = Buscar(valor);

            if (encontrado == null)
                return;

            // Caso: solo hay un nodo
            if (encontrado == _nodoInicial && encontrado.Siguiente == _nodoInicial)
            {
                _nodoInicial = null;
                return;
            }

            // Reconexión
            encontrado.Anterior!.Siguiente = encontrado.Siguiente;
            encontrado.Siguiente!.Anterior = encontrado.Anterior;

            // Si el que se borra es el primero
            if (encontrado == _nodoInicial)
            {
                _nodoInicial = encontrado.Siguiente;
            }
        }

        public string RecorrerAdelante()
        {
            if (_nodoInicial == null)
                return "Lista vacía";

            string datos = "";
            Nodo actual = _nodoInicial;

            do
            {
                datos += actual.Valor + Environment.NewLine;
                actual = actual.Siguiente!;
            }
            while (actual != _nodoInicial);

            return datos;
        }

        public string RecorrerAtras()
        {
            if (_nodoInicial == null)
                return "Lista vacía";

            string datos = "";
            Nodo actual = _nodoInicial.Anterior!;

            do
            {
                datos += actual.Valor + Environment.NewLine;
                actual = actual.Anterior!;
            }
            while (actual != _nodoInicial.Anterior);

            return datos;
        }
    }
}

internal class Program
{
    static void Main(string[] args)
    {
        ListaDoblementeLigadaCircular lista = new ListaDoblementeLigadaCircular();

        lista.Agregar("A");
        lista.Agregar("B");
        lista.Agregar("C");
        lista.Agregar("D");

        Console.WriteLine("Recorrido hacia adelante:");
        Console.WriteLine(lista.RecorrerAdelante());

        Console.WriteLine("Recorrido hacia atrás:");
        Console.WriteLine(lista.RecorrerAtras());

        Console.WriteLine("\nEliminando B...");
        lista.Eliminar("B");

        Console.WriteLine("Recorrido hacia adelante:");
        Console.WriteLine(lista.RecorrerAdelante());
    }
}