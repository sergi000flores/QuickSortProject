namespace QuickSort.Core;

/// <summary>Dirección del ordenamiento.</summary>
public enum SortOrder
{
    /// <summary>De menor a mayor (0 → 9, A → Z).</summary>
    Ascending,
    /// <summary>De mayor a menor (9 → 0, Z → A).</summary>
    Descending
}

/// <summary>Formas de elegir el pivote en cada partición.</summary>
public enum PivotStrategy
{
    First,
    Last,
    Random,
    MedianOfThree
}

public static class PivotExtensions
{
    public static string DisplayName(this PivotStrategy s) => s switch
    {
        PivotStrategy.First => "Primer elemento",
        PivotStrategy.Last => "Último elemento",
        PivotStrategy.Random => "Selección aleatoria",
        _ => "Mediana de tres"
    };

    public static string DisplayName(this SortOrder o) =>
        o == SortOrder.Ascending ? "Ascendente" : "Descendente";
}
