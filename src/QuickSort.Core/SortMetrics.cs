using System.Diagnostics;

namespace QuickSort.Core;

/// <summary>Métricas exactas de una ejecución de Quicksort.</summary>
public sealed class SortMetrics
{
    /// <summary>Número de elementos ordenados.</summary>
    public int Length { get; init; }

    /// <summary>Comparaciones entre elementos (incluye las de la mediana de tres).</summary>
    public long Comparisons { get; init; }

    /// <summary>Intercambios realizados entre dos posiciones distintas.</summary>
    public long Swaps { get; init; }

    /// <summary>Tiempo transcurrido medido con <see cref="Stopwatch"/>, en ticks.</summary>
    public long ElapsedTicks { get; init; }

    /// <summary>Tiempo transcurrido en milisegundos.</summary>
    public double ElapsedMilliseconds => ElapsedTicks * 1000.0 / Stopwatch.Frequency;

    public override string ToString() =>
        $"n={Length}, comparaciones={Comparisons}, intercambios={Swaps}, tiempo={ElapsedMilliseconds:F4} ms ({ElapsedTicks} ticks)";
}
