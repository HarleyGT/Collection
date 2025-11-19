using System;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using HashSet_SortedSet.Entities;
namespace HashSet_SortedSet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Coleções de conjunto 
            Console.Write("Escolha, HashSer(1) SortedSet(2) HashComparision(3): ");
            int opt = int.Parse(Console.ReadLine());

            switch (opt)
            {
                case 1:
                    DoHashSet();
                    break;
                case 2:
                    DoSortedSet();
                    break;
                case 3:
                    HashComparison();
                    break;
                default:
                    Console.WriteLine("Invalid Option");
                    break;
            }

            static void DoHashSet()
            {
                HashSet<int> set = new HashSet<int>();

                int n = 0;
                while (n <= 1000)
                {
                    set.Add(n);
                    n++;
                }

                Random random = new Random();
                int randomNumber;
                for (int i = 0; i <= 5; i++)
                {
                    randomNumber = random.Next(1, 1000);
                    set.Remove(randomNumber);
                    set.Add(random.Next(1001, 9999));
                    set.Add(randomNumber);
                }

                int lastItem = 0;
                foreach (int item in set)
                {
                    if (lastItem != 0 && lastItem != item - 1)
                    {
                        Console.WriteLine(item + " Prior number doesen't match sequence");
                        //break;
                    }
                    else
                    {
                        Console.WriteLine(item);
                    }
                    //PrintHashSetBuckets(set);
                    lastItem = item;
                }
            }

            static void DoSortedSet()
            {
                SortedSet<int> a = new SortedSet<int>() { 0, 2, 4, 5, 6, 7, 8, 10 };
                SortedSet<int> b = new SortedSet<int>() { 1, 3, 5, 6, 7, 8, 9, 10 };

                Console.Write("Conjunto A:                          ");
                PrintCollection(a);
                Console.Write("Conjunto B:                          ");
                PrintCollection(b);

                // Union
                SortedSet<int> c = new SortedSet<int>(a);
                c.UnionWith(b);
                Console.Write("União de a+b = Conjunto C:           ");
                PrintCollection(c);

                //Intersection
                SortedSet<int> d = new SortedSet<int>(a);
                d.IntersectWith(b);
                Console.Write("Intersecção de a e b = Conjunto D:   ");
                PrintCollection(d);

                //difference
                SortedSet<int> e = new SortedSet<int>(a);
                e.ExceptWith(b);
                Console.Write("Diferença de a e b = Conjunto E:     ");
                PrintCollection(e);
            }

            static void PrintCollection<T>(IEnumerable<T> collection)
            {
                foreach (T item in collection)
                {
                    Console.Write(item + " ");
                }
                Console.WriteLine();
            }

            static void HashComparison()
            {
                HashSet<Product> a = new HashSet<Product>();
                a.Add(new Product("TV", 900.00));
                a.Add(new Product("Notebook", 1200.00));

                HashSet<Point> b = new HashSet<Point>();
                b.Add(new Point(3, 4));
                b.Add(new Point(5, 10));

                Product prod = new Product("Notebook", 1200.00);
                Console.WriteLine(a.Contains(prod));

                Point p = new Point(5, 10);

                Console.WriteLine(b.Contains(p));
            }
            /*
            static void PrintHashSetBuckets(HashSet<int> set)
            {
                // Obtém os campos privados "_buckets" e "_entries"
                var bucketsField = typeof(HashSet<int>).GetField("_buckets", BindingFlags.NonPublic | BindingFlags.Instance);
                var entriesField = typeof(HashSet<int>).GetField("_entries", BindingFlags.NonPublic | BindingFlags.Instance);

                var buckets = (int[]?)bucketsField?.GetValue(set);
                var entries = (Array?)entriesField?.GetValue(set);

                if (buckets == null || entries == null)
                {
                    Console.WriteLine("Não foi possível acessar os campos internos (versão do .NET diferente?).");
                    return;
                }

                Console.WriteLine($"Capacidade interna (quantidade de buckets): {buckets.Length}\n");

                for (int i = 0; i < buckets.Length; i++)
                {
                    Console.Write($"Bucket {i:D2}: ");

                    int entryIndex = buckets[i] - 1; // buckets guardam índice + 1, ou 0 se vazio
                    if (entryIndex < 0)
                    {
                        Console.WriteLine("vazio");
                        continue;
                    }

                    while (entryIndex >= 0)
                    {
                        // A estrutura Entry<T> é interna, então precisamos acessar via reflexão também
                        var entry = entries.GetValue(entryIndex);
                        var valueField = entry.GetType().GetField("Value");
                        var hashField = entry.GetType().GetField("HashCode");
                        var nextField = entry.GetType().GetField("Next");

                        int value = (int)(valueField?.GetValue(entry) ?? -1);
                        int hash = (int)(hashField?.GetValue(entry) ?? -1);
                        int next = (int)(nextField?.GetValue(entry) ?? -1);

                        Console.Write($"{value} (hash={hash})");

                        if (next != -1)
                            Console.Write($" -> ");

                        entryIndex = next;
                    }

                    Console.WriteLine();
                }
            }
            */
        }
    }
}