using System;
using System.Collections.Generic;
using System.Linq;

namespace ListaDobleGenericaApp
{
    // ==========================
    // Nodo genérico
    // ==========================
    public class Node<T>
    {
        public T Value;
        public Node<T>? Next;
        public Node<T>? Prev;

        public Node(T value) => Value = value;
    }

    // ==========================
    // Lista doblemente ligada genérica (con orden)
    // ==========================
    public class DoublyLinkedList<T> where T : IComparable<T>
    {
        private Node<T>? _head;
        private Node<T>? _tail;
        private int _count;
        private bool _ascending = true; // Orden actual de la lista (por defecto ascendente)

        public int Count => _count;
        public bool IsAscending => _ascending;

        // Inserta respetando el orden ACTUAL (_ascending)
        public void Add(T value)
        {
            var newNode = new Node<T>(value);

            if (_head is null)
            {
                _head = _tail = newNode;
                _count = 1;
                return;
            }

            // Insertar al inicio
            if (Compare(value, _head.Value) <= 0)
            {
                newNode.Next = _head;
                _head.Prev = newNode;
                _head = newNode;
                _count++;
                return;
            }

            // Insertar al final
            if (Compare(value, _tail!.Value) >= 0)
            {
                _tail.Next = newNode;
                newNode.Prev = _tail;
                _tail = newNode;
                _count++;
                return;
            }

            // Insertar en el medio
            var current = _head;
            while (current is not null)
            {
                if (Compare(value, current.Value) <= 0)
                {
                    // Insertar antes de current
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

        // Devuelve true si existe al menos una ocurrencia
        public bool Exists(T value) => FindFirst(value) is not null;

        // Elimina la PRIMERA ocurrencia. Retorna true si eliminó.
        public bool RemoveFirst(T value)
        {
            var node = FindFirst(value);
            if (node is null) return false;

            RemoveNode(node);
            return true;
        }

        // Elimina TODAS las ocurrencias. Retorna cuántas eliminó.
        public int RemoveAll(T value)
        {
            int removed = 0;
            var current = _head;
            while (current is not null)
            {
                if (Equals(current.Value, value))
                {
                    var toRemove = current;
                    current = current.Next;
                    RemoveNode(toRemove);
                    removed++;
                }
                else
                {
                    current = current.Next;
                }
            }
            return removed;
        }

        // Ordenar DESCENDENTEMENTE (cambia el orden de la lista)
        public void SortDescending()
        {
            if (!_ascending) return; // ya está en descendente
            ReverseLinks();
            _ascending = false;
        }

        // (Extra) Ordenar ASCENDENTEMENTE para volver al estado original
        public void SortAscending()
        {
            if (_ascending) return;
            ReverseLinks();
            _ascending = true;
        }

        // Recorrido hacia adelante
        public IEnumerable<T> Forward()
        {
            var current = _head;
            while (current is not null)
            {
                yield return current.Value;
                current = current.Next;
            }
        }

        // Recorrido hacia atrás
        public IEnumerable<T> Backward()
        {
            var current = _tail;
            while (current is not null)
            {
                yield return current.Value;
                current = current.Prev;
            }
        }

        // Modas (todas las que empatan con la mayor frecuencia)
        public (List<T> Modes, int MaxFreq) GetModes()
        {
            var freq = GetFrequencies();
            if (freq.Count == 0) return (new List<T>(), 0);
            int max = freq.Values.Max();
            var modes = freq.Where(kv => kv.Value == max).Select(kv => kv.Key).ToList();
            return (modes, max);
        }

        // Frecuencias por valor
        public Dictionary<T, int> GetFrequencies()
        {
            var dict = new Dictionary<T, int>();
            var current = _head;
            while (current is not null)
            {
                if (!dict.TryGetValue(current.Value, out int c)) dict[current.Value] = 1;
                else dict[current.Value] = c + 1;
                current = current.Next;
            }
            return dict;
        }

        // Histograma simple con asteriscos (orden natural ascendente para lectura)
        public IEnumerable<string> BuildHistogramLines()
        {
            var freq = GetFrequencies();
            // Para mostrar el gráfico SIEMPRE en ascendente (legible), ordenamos por valor ascendente
            var sortedKeys = freq.Keys.ToList();
            sortedKeys.Sort(); // usa IComparable<T>

            foreach (var key in sortedKeys)
            {
                yield return $"{key} {new string('*', freq[key])}";
            }
        }

        // --------------------------
        // Helpers internos
        // --------------------------
        private Node<T>? FindFirst(T value)
        {
            var current = _head;
            while (current is not null)
            {
                if (Equals(current.Value, value)) return current;
                current = current.Next;
            }
            return null;
        }

        private void RemoveNode(Node<T> node)
        {
            if (node.Prev is null) // es head
            {
                _head = node.Next;
                if (_head is not null) _head.Prev = null;
            }
            else
            {
                node.Prev.Next = node.Next;
            }

            if (node.Next is null) // es tail
            {
                _tail = node.Prev;
                if (_tail is not null) _tail.Next = null;
            }
            else
            {
                node.Next.Prev = node.Prev;
            }

            _count--;
            if (_count == 0)
            {
                _head = _tail = null;
            }
        }

        // Cambia todos los punteros Next/Prev (O(n)). Útil para alternar entre asc/desc rápidamente.
        private void ReverseLinks()
        {
            var current = _head;
            Node<T>? temp = null;
            _tail = _head;

            while (current is not null)
            {
                temp = current.Prev;
                current.Prev = current.Next;
                current.Next = temp;
                current = current.Prev; // avanzar (era next antes de swap)
            }

            if (temp is not null)
            {
                _head = temp.Prev; // al final, temp está en el antiguo head
            }
        }

        // Comparación respetando dirección actual del orden
        private int Compare(T a, T b)
        {
            int cmp = a.CompareTo(b);
            return _ascending ? cmp : -cmp;
        }
    }

    // ==========================
    // Consola / Menú
    // ==========================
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
            if (tipo == "1")
            {
                RunMenu<int>(TryParseInt, "int");
            }
            else
            {
                RunMenu<string>(TryParseString, "string");
            }
        }

        private static void RunMenu<T>(Func<string?, (bool ok, T value)> parser, string tipo)
            where T : IComparable<T>
        {
            var list = new DoublyLinkedList<T>();
            Console.WriteLine($"\nTrabajando con lista de: {tipo}");
            Console.WriteLine("Los elementos se insertan manteniendo el ORDEN ACTUAL de la lista.");
            Console.WriteLine("Por defecto, la lista inicia en ORDEN ASCENDENTE.\n");

            while (true)
            {
                PrintMenu(list.IsAscending);
                Console.Write("Elige una opción: ");
                var op = Console.ReadLine();

                switch (op)
                {
                    case "1": // Adicionar (insertar ordenado según estado actual)
                        {
                            var val = ReadValue<T>(parser, "Ingrese el valor a adicionar");
                            list.Add(val);
                            Console.WriteLine("  Insertado en la posición ordenada correspondiente.");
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

                    case "4": // Ordenar descendentemente
                        {
                            list.SortDescending();
                            Console.WriteLine("  La lista ahora está en ORDEN DESCENDENTE.");
                            break;
                        }

                    case "5": // Mostrar moda(s)
                        {
                            var (modes, max) = list.GetModes();
                            if (list.Count == 0)
                            {
                                Console.WriteLine("Lista vacía.");
                            }
                            else if (max <= 1)
                            {
                                Console.WriteLine("No hay moda (todas las ocurrencias son 1).");
                            }
                            else
                            {
                                Console.WriteLine($"Moda(s) con frecuencia {max}: {string.Join(", ", modes)}");
                            }
                            break;
                        }

                    case "6": // Mostrar gráfico
                        {
                            if (list.Count == 0)
                            {
                                Console.WriteLine("Lista vacía.");
                            }
                            else
                            {
                                Console.WriteLine("Gráfico de ocurrencias (ascendente):");
                                foreach (var line in list.BuildHistogramLines())
                                    Console.WriteLine(line);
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

                    case "8": // Eliminar una ocurrencia
                        {
                            var val = ReadValue<T>(parser, "Valor a eliminar (primera ocurrencia)");
                            Console.WriteLine(list.RemoveFirst(val)
                                ? "  Se eliminó la primera ocurrencia."
                                : "No se encontró el valor.");
                            break;
                        }

                    case "9": // Eliminar todas las ocurrencias
                        {
                            var val = ReadValue<T>(parser, "Valor a eliminar (todas las ocurrencias)");
                            int n = list.RemoveAll(val);
                            Console.WriteLine(n > 0
                                ? $"  Se eliminaron {n} ocurrencia(s)."
                                : "No se encontraron ocurrencias.");
                            break;
                        }

                    case "0": // Salir
                        Console.WriteLine("Saliendo... ¡Hasta luego!");
                        return;

                    // (Extra opcional para demos) volver a ascendente
                    case "A":
                    case "a":
                        {
                            list.SortAscending();
                            Console.WriteLine("  La lista ahora está en ORDEN ASCENDENTE.");
                            break;
                        }

                    default:
                        Console.WriteLine("Opción inválida, intenta de nuevo.");
                        break;
                }

                Console.WriteLine();
            }
        }

        private static void PrintMenu(bool isAscending)
        {
            Console.WriteLine("──────────────────────────────────────────");
            Console.WriteLine("1. Adicionar (inserción ordenada)");
            Console.WriteLine("2. Mostrar hacia adelante");
            Console.WriteLine("3. Mostrar hacia atrás");
            Console.WriteLine("4. Ordenar DESCENDENTEMENTE");
            Console.WriteLine("5. Mostrar la(s) moda(s)");
            Console.WriteLine("6. Mostrar gráfico de ocurrencias");
            Console.WriteLine("7. Existe");
            Console.WriteLine("8. Eliminar una ocurrencia");
            Console.WriteLine("9. Eliminar todas las ocurrencias");
            Console.WriteLine("0. Salir");
            Console.WriteLine($"Estado de orden actual: {(isAscending ? "ASCENDENTE" : "DESCENDENTE")}");
            Console.WriteLine("(Atajo opcional) A: Ordenar ASCENDENTEMENTE");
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
