using System;
using System.Collections.Generic;
using System.Linq;

namespace ListaDobleGenericaApp
{
    public class Node<T>
    {
        public T Value;
        public Node<T>? Next;
        public Node<T>? Prev;
        public Node(T value) => Value = value;
    }

    public class DoublyLinkedList<T> where T : IComparable<T>
    {
        private Node<T>? _head;
        private Node<T>? _tail;
        private int _count;

        // Vista actual: false = ascendente (por defecto), true = descendente
        private bool _descendingView = false;
        public bool IsDescendingView => _descendingView;
        public int Count => _count;

        // Inserta SIEMPRE en orden ASCENDENTE (invariante interno)
        public void Add(T value)
        {
            var newNode = new Node<T>(value);

            if (_head is null)
            {
                _head = _tail = newNode;
                _count = 1;
                return;
            }

            // Insertar al inicio (ascendente)
            if (value.CompareTo(_head.Value) <= 0)
            {
                newNode.Next = _head;
                _head.Prev = newNode;
                _head = newNode;
                _count++;
                return;
            }

            // Insertar al final (ascendente)
            if (value.CompareTo(_tail!.Value) >= 0)
            {
                _tail.Next = newNode;
                newNode.Prev = _tail;
                _tail = newNode;
                _count++;
                return;
            }

            // Insertar en el medio (buscando la primera posición >= value)
            var current = _head;
            while (current is not null)
            {
                if (value.CompareTo(current.Value) <= 0)
                {
                    var prev = current.Prev!;
                    prev.Next = newNode;
                    newNode.Prev = prev;
                    newNode.Next = current;
                    current.Prev = newNode;
                    _count++;
                    return;
                }
                current = current.Next;
            }
        }

        // Cambia la VISTA (no el almacenamiento)
        public void SetDescendingView() => _descendingView = true;
        public void SetAscendingView() => _descendingView = false;

        // Mostrar hacia adelante según vista
        public IEnumerable<T> Forward()
        {
            if (!_descendingView)
            {
                var cur = _head;
                while (cur is not null) { yield return cur.Value; cur = cur.Next; }
            }
            else
            {
                var cur = _tail;
                while (cur is not null) { yield return cur.Value; cur = cur.Prev; }
            }
        }

        // Mostrar hacia atrás según vista
        public IEnumerable<T> Backward()
        {
            if (!_descendingView)
            {
                var cur = _tail;
                while (cur is not null) { yield return cur.Value; cur = cur.Prev; }
            }
            else
            {
                var cur = _head;
                while (cur is not null) { yield return cur.Value; cur = cur.Next; }
            }
        }

        // Existe al menos una ocurrencia
        public bool Exists(T value) => FindFirst(value) is not null;

        // Eliminar PRIMERA ocurrencia según vista actual
        public bool RemoveFirst(T value)
        {
            var node = FindFirst(value);
            if (node is null) return false;
            RemoveNode(node);
            return true;
        }

        // Eliminar TODAS las ocurrencias
        public int RemoveAll(T value)
        {
            int removed = 0;
            var cur = _head;
            while (cur is not null)
            {
                if (Equals(cur.Value, value))
                {
                    var toRemove = cur;
                    cur = cur.Next;
                    RemoveNode(toRemove);
                    removed++;
                }
                else cur = cur.Next;
            }
            return removed;
        }

        // Modas
        public (List<T> Modes, int MaxFreq) GetModes()
        {
            var freq = GetFrequencies();
            if (freq.Count == 0) return (new List<T>(), 0);
            int max = freq.Values.Max();
            var modes = freq.Where(kv => kv.Value == max).Select(kv => kv.Key).ToList();
            return (modes, max);
        }

        // Frecuencias
        public Dictionary<T, int> GetFrequencies()
        {
            var dict = new Dictionary<T, int>();
            var cur = _head;
            while (cur is not null)
            {
                if (!dict.TryGetValue(cur.Value, out int c)) dict[cur.Value] = 1;
                else dict[cur.Value] = c + 1;
                cur = cur.Next;
            }
            return dict;
        }

        // Histograma (siempre en ascendente para lectura)
        public IEnumerable<string> BuildHistogramLines()
        {
            var freq = GetFrequencies();
            var keys = freq.Keys.ToList();
            keys.Sort(); // ascendente
            foreach (var k in keys)
                yield return $"{k} {new string('*', freq[k])}";
        }

        // ================= Helpers =================
        private Node<T>? FindFirst(T value)
        {
            if (!_descendingView)
            {
                // Vista ascendente: buscar de head → tail
                var cur = _head;
                while (cur is not null)
                {
                    if (Equals(cur.Value, value)) return cur;
                    cur = cur.Next;
                }
                return null;
            }
            else
            {
                // Vista descendente: buscar de tail → head (primera “visible”)
                var cur = _tail;
                while (cur is not null)
                {
                    if (Equals(cur.Value, value)) return cur;
                    cur = cur.Prev;
                }
                return null;
            }
        }

        private void RemoveNode(Node<T> node)
        {
            if (node.Prev is null) // head
            {
                _head = node.Next;
                if (_head is not null) _head.Prev = null;
            }
            else node.Prev.Next = node.Next;

            if (node.Next is null) // tail
            {
                _tail = node.Prev;
                if (_tail is not null) _tail.Next = null;
            }
            else node.Next.Prev = node.Prev;

            _count--;
            if (_count == 0) _head = _tail = null;
        }
    }

    public static class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== LISTA DOBLEMENTE LIGADA GENÉRICA ===");
            Console.WriteLine("Seleccione el tipo de dato:");
            Console.WriteLine("1) Enteros");
            Console.WriteLine("2) Texto (string)");
            Console.Write("Opción: ");
            var tipo = Console.ReadLine();

            if (tipo == "1") RunMenu<int>(TryParseInt, "int");
            else RunMenu<string>(TryParseString, "string");
        }

        private static void RunMenu<T>(Func<string?, (bool ok, T value)> parser, string tipo)
            where T : IComparable<T>
        {
            var list = new DoublyLinkedList<T>();
            Console.WriteLine($"\nTrabajando con lista de: {tipo}");
            Console.WriteLine("Regla: los elementos se INSERTAN SIEMPRE en ORDEN ASCENDENTE.\n");

            while (true)
            {
                PrintMenu(list.IsDescendingView);
                Console.Write("Elige una opción: ");
                var op = Console.ReadLine();

                switch (op)
                {
                    case "1": // Adicionar
                    {
                        var val = ReadValue<T>(parser, "Ingrese el valor a adicionar");
                        list.Add(val);
                        Console.WriteLine("✔ Insertado (ascendente).");
                        break;
                    }

                    case "2": // Mostrar hacia adelante
                    {
                        var items = string.Join(", ", list.Forward());
                        Console.WriteLine($"Lista →: [{items}]");
                        break;
                    }

                    case "3": // Mostrar hacia atrás
                    {
                        var items = string.Join(", ", list.Backward());
                        Console.WriteLine($"Lista ←: [{items}]");
                        break;
                    }

                    case "4": // Ordenar descendentemente (cambia vista)
                    {
                        list.SetDescendingView();
                        Console.WriteLine("✔ Vista DESCENDENTE activada (la lista interna sigue ascendente).");
                        break;
                    }

                    case "5": // Modas
                    {
                        var (modes, max) = list.GetModes();
                        if (list.Count == 0) Console.WriteLine("Lista vacía.");
                        else if (max <= 1) Console.WriteLine("No hay moda (todas con frecuencia 1).");
                        else Console.WriteLine($"Moda(s) con frecuencia {max}: {string.Join(", ", modes)}");
                        break;
                    }

                    case "6": // Gráfico
                    {
                        if (list.Count == 0) Console.WriteLine("Lista vacía.");
                        else
                        {
                            Console.WriteLine("Gráfico de ocurrencias (ascendente):");
                            foreach (var line in list.BuildHistogramLines()) Console.WriteLine(line);
                        }
                        break;
                    }

                    case "7": // Existe
                    {
                        var val = ReadValue<T>(parser, "Valor a buscar");
                        Console.WriteLine(list.Exists(val)
                            ? "Sí, el elemento EXISTE en la lista."
                            : "No existe ese elemento en la lista.");
                        break;
                    }

                    case "8": // Eliminar una ocurrencia (según primera visible en la vista actual)
                    {
                        var val = ReadValue<T>(parser, "Valor a eliminar (primera ocurrencia)");
                        Console.WriteLine(list.RemoveFirst(val)
                            ? "✔ Se eliminó la primera ocurrencia (según vista actual)."
                            : "No se encontró el valor.");
                        break;
                    }

                    case "9": // Eliminar todas las ocurrencias
                    {
                        var val = ReadValue<T>(parser, "Valor a eliminar (todas las ocurrencias)");
                        int n = list.RemoveAll(val);
                        Console.WriteLine(n > 0 ? $"✔ Se eliminaron {n} ocurrencia(s)." : "No se encontraron ocurrencias.");
                        break;
                    }

                    case "0":
                        Console.WriteLine("Saliendo... ¡Hasta luego!");
                        return;

                    case "A":
                    case "a": // Volver a vista ascendente
                    {
                        list.SetAscendingView();
                        Console.WriteLine("✔ Vista ASCENDENTE activada.");
                        break;
                    }

                    default:
                        Console.WriteLine("Opción inválida, intenta de nuevo.");
                        break;
                }

                Console.WriteLine();
            }
        }

        private static void PrintMenu(bool isDesc)
        {
            Console.WriteLine("──────────────────────────────────────────");
            Console.WriteLine("1. Adicionar (inserción SIEMPRE ascendente)");
            Console.WriteLine("2. Mostrar hacia adelante");
            Console.WriteLine("3. Mostrar hacia atrás");
            Console.WriteLine("4. Ordenar DESCENDENTEMENTE (cambiar vista)");
            Console.WriteLine("5. Mostrar la(s) moda(s)");
            Console.WriteLine("6. Mostrar gráfico de ocurrencias");
            Console.WriteLine("7. Existe");
            Console.WriteLine("8. Eliminar una ocurrencia");
            Console.WriteLine("9. Eliminar todas las ocurrencias");
            Console.WriteLine("0. Salir");
            Console.WriteLine($"Vista actual: {(isDesc ? "DESCENDENTE" : "ASCENDENTE")}  (Atajo: A → Vista Ascendente)");
        }

        private static T ReadValue<T>(Func<string?, (bool ok, T value)> parser, string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                var input = Console.ReadLine();
                var (ok, val) = parser(input);
                if (ok) return val;
                Console.WriteLine("Entrada inválida. Intenta de nuevo.");
            }
        }

        private static (bool ok, int value) TryParseInt(string? s)
        {
            if (int.TryParse(s, out int v)) return (true, v);
            return (false, default);
        }

        private static (bool ok, string value) TryParseString(string? s)
        {
            if (!string.IsNullOrWhiteSpace(s)) return (true, s.Trim());
            return (false, string.Empty);
        }
    }
}
