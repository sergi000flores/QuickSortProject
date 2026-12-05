using System.Diagnostics;

namespace QuickSort.Core;

/// <summary>
/// Quicksort genérico, implementado desde cero (sin Array.Sort, List.Sort ni LINQ).
/// Funciona con cualquier T comparable: int, double, decimal, char, string...
/// </summary>
public static class QuickSorter
{
    /// <summary>
    /// Ordena <paramref name="array"/> en el lugar (in-place) usando <see cref="IComparable{T}"/>.
    /// </summary>
    /// <param name="array">Arreglo a ordenar (se modifica).</param>
    /// <param name="order">Ascendente (0→9, A→Z) o descendente (9→0, Z→A).</param>
    /// <param name="pivot">Estrategia de selección del pivote.</param>
    /// <param name="rng">Generador usado solo por la estrategia aleatoria.</param>
    /// <returns>Comparaciones, intercambios y tiempo medido con Stopwatch.</returns>
    public static SortMetrics Sort<T>(
        T[] array,
        SortOrder order = SortOrder.Ascending,
        PivotStrategy pivot = PivotStrategy.MedianOfThree,
        Random? rng = null) where T : IComparable<T>
    {
        // La dirección se resuelve con el delegado de comparación: descendente = comparar al revés.
        Comparison<T> comparison = order == SortOrder.Ascending
            ? (a, b) => a.CompareTo(b)
            : (a, b) => b.CompareTo(a);
        return Sort(array, comparison, pivot, rng);
    }

    /// <summary>
    /// Versión con delegado <see cref="Comparison{T}"/>: permite ordenar cualquier tipo,
    /// aunque no implemente IComparable (por ejemplo, ordenar por una propiedad).
    /// </summary>
    public static SortMetrics Sort<T>(
        T[] array,
        Comparison<T> comparison,
        PivotStrategy pivot = PivotStrategy.MedianOfThree,
        Random? rng = null)
    {
        ArgumentNullException.ThrowIfNull(array);
        ArgumentNullException.ThrowIfNull(comparison);

        var engine = new Engine<T>(array, comparison, pivot, rng ?? Random.Shared);
        long start = Stopwatch.GetTimestamp();
        engine.Run();
        long ticks = Stopwatch.GetTimestamp() - start;

        return new SortMetrics
        {
            Length = array.Length,
            Comparisons = engine.Comparisons,
            Swaps = engine.Swaps,
            ElapsedTicks = ticks
        };
    }

    /// <summary>Indica si el arreglo está ordenado en la dirección pedida.</summary>
    public static bool IsSorted<T>(T[] array, SortOrder order = SortOrder.Ascending) where T : IComparable<T>
    {
        for (int i = 1; i < array.Length; i++)
        {
            int c = array[i - 1].CompareTo(array[i]);
            if (order == SortOrder.Ascending ? c > 0 : c < 0) return false;
        }
        return true;
    }

    private sealed class Engine<T>
    {
        private readonly T[] a;
        private readonly Comparison<T> cmp;
        private readonly PivotStrategy strategy;
        private readonly Random rng;

        public long Comparisons;
        public long Swaps;

        public Engine(T[] array, Comparison<T> comparison, PivotStrategy s, Random random)
        {
            a = array; cmp = comparison; strategy = s; rng = random;
        }

        public void Run() => Sort(0, a.Length - 1);

        private int Cmp(T x, T y) { Comparisons++; return cmp(x, y); }

        private void Swap(int i, int j)
        {
            if (i == j) return;                    // no se cuenta un "intercambio" de una posición consigo misma
            (a[i], a[j]) = (a[j], a[i]);
            Swaps++;
        }

        // Recursivo sobre la parte MÁS PEQUEÑA y en bucle sobre la más grande:
        // la pila de llamadas nunca pasa de O(log n), incluso en el peor caso.
        private void Sort(int lo, int hi)
        {
            while (lo < hi)
            {
                int p = Partition(lo, hi);
                if (p - lo < hi - p) { Sort(lo, p - 1); lo = p + 1; }
                else { Sort(p + 1, hi); hi = p - 1; }
            }
        }

        // Partición de Lomuto: el pivote se deja al final, i marca el borde del grupo izquierdo.
        private int Partition(int lo, int hi)
        {
            Swap(ChoosePivot(lo, hi), hi);
            T pivot = a[hi];
            int i = lo - 1;
            for (int j = lo; j < hi; j++)
            {
                if (Cmp(a[j], pivot) <= 0)         // "precede o es igual" según la dirección
                {
                    i++;
                    Swap(i, j);
                }
            }
            Swap(i + 1, hi);                       // el pivote queda en su posición definitiva
            return i + 1;
        }

        private int ChoosePivot(int lo, int hi) => strategy switch
        {
            PivotStrategy.First => lo,
            PivotStrategy.Last => hi,
            PivotStrategy.Random => rng.Next(lo, hi + 1),
            _ => MedianIndex(lo, lo + (hi - lo) / 2, hi)
        };

        private int MedianIndex(int x, int y, int z)
        {
            if (Cmp(a[x], a[y]) < 0)
            {
                if (Cmp(a[y], a[z]) < 0) return y;
                return Cmp(a[x], a[z]) < 0 ? z : x;
            }
            if (Cmp(a[x], a[z]) < 0) return x;
            return Cmp(a[y], a[z]) < 0 ? z : y;
        }
    }
}
