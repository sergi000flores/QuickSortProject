using System.Diagnostics;
using System.Globalization;
using System.Text;
using QuickSort.Core;

namespace QuickSort.Benchmark;

/// <summary>
/// Benchmark de consola para Quicksort.
///   dotnet run -c Release                      -> tamaños 100 ... 100,000
///   dotnet run -c Release -- --quick           -> tamaños 100, 1,000 y 10,000
///   dotnet run -c Release -- --full-quadratic  -> NO omite los casos O(n²) con n grande (puede tardar mucho)
/// Array.Sort solo se usa como REFERENCIA (validar el resultado y comparar tiempos), nunca para ordenar.
/// </summary>
internal static class Program
{
    private enum Scenario { Aleatorio, Ordenado, Invertido }

    private sealed record Row(Scenario Scenario, int N, PivotStrategy Pivot, bool Skipped,
                              double Ms, long Ticks, long Comparisons, long Swaps, bool Ok, double RefMs);

    private static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        bool quick = args.Contains("--quick");
        int quadraticCap = args.Contains("--full-quadratic") ? int.MaxValue : 10_000;
        int[] sizes = quick ? new[] { 100, 1_000, 10_000 } : new[] { 100, 1_000, 10_000, 50_000, 100_000 };
        const int reps = 5;

        Banner();
#if DEBUG
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("AVISO: estás en modo Debug. Para tiempos reales ejecuta:  dotnet run -c Release\n");
        Console.ResetColor();
#endif

        TypesDemo();
        var rows = RunBenchmark(sizes, quadraticCap, reps);
        PrintTable(rows);
        TypesBenchmark();
        SaveFiles(rows);

        bool allOk = rows.Where(r => !r.Skipped).All(r => r.Ok);
        Console.WriteLine(allOk ? "\nTodas las ordenaciones fueron verificadas contra Array.Sort (solo referencia)."
                                : "\n¡ATENCIÓN! Alguna ordenación no coincide con la referencia.");
        return allOk ? 0 : 1;
    }

    // ------------------------------------------------------------------ demo de tipos y direcciones

    private static void TypesDemo()
    {
        Section("1) Genericidad y dirección: int, double, char y string");
        Demo("int", new[] { 7, 2, 1, 6, 8, 5, 3, 4 });
        Demo("double", new[] { 3.5, -1.25, 9.99, 0.1, 2.718, 3.14 });
        Demo("char", "quicksort".ToCharArray());
        Demo("string", new[] { "pera", "manzana", "uva", "kiwi", "mango", "fresa" });
        Console.WriteLine();
    }

    private static void Demo<T>(string name, T[] source) where T : IComparable<T>
    {
        foreach (var order in new[] { SortOrder.Ascending, SortOrder.Descending })
        {
            var copy = (T[])source.Clone();
            var m = QuickSorter.Sort(copy, order, PivotStrategy.Last);
            bool ok = QuickSorter.IsSorted(copy, order);
            Console.WriteLine($"{name,-7} {order.DisplayName(),-11} [{string.Join(", ", copy)}]");
            Console.WriteLine($"{"",-19} comparaciones={m.Comparisons}, intercambios={m.Swaps}, {m.ElapsedMilliseconds:F4} ms  {(ok ? "OK" : "ERROR")}");
        }
    }

    // ------------------------------------------------------------------ benchmark principal

    private static List<Row> RunBenchmark(int[] sizes, int quadraticCap, int reps)
    {
        Section("2) Benchmark: tamaños x escenarios x estrategia de pivote (int, ascendente)");
        Console.WriteLine($"Repeticiones por medición: {reps} (se reporta la mediana del tiempo). Semilla de datos fija = reproducible.");
        Console.WriteLine($"Casos O(n²) (primer/último elemento con datos ordenados o invertidos) omitidos si n > {quadraticCap:N0}.\n");

        // Calentamiento del JIT
        var warm = MakeData(Scenario.Aleatorio, 2_000);
        QuickSorter.Sort((int[])warm.Clone(), SortOrder.Ascending, PivotStrategy.MedianOfThree);
        QuickSorter.Sort((int[])warm.Clone(), SortOrder.Ascending, PivotStrategy.Last);
        Array.Sort((int[])warm.Clone());

        var strategies = new[] { PivotStrategy.Last, PivotStrategy.MedianOfThree, PivotStrategy.Random };
        var rows = new List<Row>();

        foreach (var scenario in Enum.GetValues<Scenario>())
        foreach (int n in sizes)
        {
            var data = MakeData(scenario, n);

            // Referencia: Array.Sort (solo para validar y comparar tiempos)
            var reference = (int[])data.Clone();
            var refTimes = new double[reps];
            for (int r = 0; r < reps; r++)
            {
                var tmp = (int[])data.Clone();
                long t0 = Stopwatch.GetTimestamp();
                Array.Sort(tmp);
                refTimes[r] = (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency;
                if (r == 0) reference = tmp;
            }
            double refMs = Median(refTimes);

            foreach (var pivot in strategies)
            {
                bool quadratic = (pivot == PivotStrategy.Last || pivot == PivotStrategy.First) && scenario != Scenario.Aleatorio;
                if (quadratic && n > quadraticCap)
                {
                    rows.Add(new Row(scenario, n, pivot, true, 0, 0, 0, 0, true, refMs));
                    continue;
                }

                var ticks = new long[reps];
                SortMetrics? first = null;
                bool ok = true;
                for (int r = 0; r < reps; r++)
                {
                    var work = (int[])data.Clone();
                    var m = QuickSorter.Sort(work, SortOrder.Ascending, pivot, new Random(1));
                    ticks[r] = m.ElapsedTicks;
                    first ??= m;
                    if (r == 0) ok = work.SequenceEqual(reference);
                }
                QuickSorter.Sort(ticks); // nuestro propio Quicksort ordena las mediciones para sacar la mediana
                long medTicks = ticks[reps / 2];
                double ms = medTicks * 1000.0 / Stopwatch.Frequency;
                rows.Add(new Row(scenario, n, pivot, false, ms, medTicks, first!.Comparisons, first.Swaps, ok, refMs));
                Console.Write('.');
            }
        }
        Console.WriteLine("\n");
        return rows;
    }

    private static int[] MakeData(Scenario s, int n)
    {
        var a = new int[n];
        switch (s)
        {
            case Scenario.Aleatorio:
                var rnd = new Random(12345);
                for (int i = 0; i < n; i++) a[i] = rnd.Next(0, 1_000_000);
                break;
            case Scenario.Ordenado:
                for (int i = 0; i < n; i++) a[i] = i;
                break;
            default:
                for (int i = 0; i < n; i++) a[i] = n - i;
                break;
        }
        return a;
    }

    private static double Median(double[] v)
    {
        var c = (double[])v.Clone();
        QuickSorter.Sort(c);
        return c[c.Length / 2];
    }

    // ------------------------------------------------------------------ salida

    private static void PrintTable(List<Row> rows)
    {
        string header = $"{"Escenario",-10} {"n",9} {"Pivote",-20} {"Tiempo ms",11} {"Ticks",12} {"Comparaciones",15} {"Intercambios",13} {"Comp/(n·log₂n)",15} {"Array.Sort ms",14} {"OK",3}";
        Console.WriteLine(header);
        Console.WriteLine(new string('-', header.Length));
        Scenario? prev = null;
        foreach (var r in rows)
        {
            if (prev != null && prev != r.Scenario) Console.WriteLine();
            prev = r.Scenario;
            if (r.Skipped)
            {
                Console.WriteLine($"{r.Scenario,-10} {r.N,9:N0} {r.Pivot.DisplayName(),-20} {"omitido (O(n²), n grande)",-68}");
                continue;
            }
            double nlogn = r.N * Math.Log2(r.N);
            Console.WriteLine($"{r.Scenario,-10} {r.N,9:N0} {r.Pivot.DisplayName(),-20} {r.Ms,11:F4} {r.Ticks,12:N0} {r.Comparisons,15:N0} {r.Swaps,13:N0} {r.Comparisons / nlogn,15:F3} {r.RefMs,14:F4} {(r.Ok ? "sí" : "NO"),3}");
        }
        Console.WriteLine($"\nStopwatch.Frequency = {Stopwatch.Frequency:N0} ticks/s. Comp/(n·log₂n) ≈ constante => O(n log n); crece con n => O(n²).");
    }

    private static void TypesBenchmark()
    {
        Section("3) Mismo algoritmo con distintos tipos (n = 10,000, aleatorio, mediana de tres)");
        const int n = 10_000;
        var r = new Random(7);
        RunType("int", Enumerable.Range(0, n).Select(k => r.Next(0, 1_000_000)).ToArray());
        RunType("double", Enumerable.Range(0, n).Select(k => r.NextDouble() * 1000).ToArray());
        RunType("char", Enumerable.Range(0, n).Select(k => (char)('a' + r.Next(26))).ToArray());
        RunType("string", Enumerable.Range(0, n).Select(k => new string(Enumerable.Range(0, 6).Select(c => (char)('a' + r.Next(26))).ToArray())).ToArray());
        Console.WriteLine();
    }

    private static void RunType<T>(string name, T[] data) where T : IComparable<T>
    {
        foreach (var order in new[] { SortOrder.Ascending, SortOrder.Descending })
        {
            var work = (T[])data.Clone();
            var m = QuickSorter.Sort(work, order, PivotStrategy.MedianOfThree);
            Console.WriteLine($"{name,-7} {order.DisplayName(),-11} {m.ElapsedMilliseconds,9:F4} ms  comparaciones={m.Comparisons,10:N0}  intercambios={m.Swaps,10:N0}  {(QuickSorter.IsSorted(work, order) ? "OK" : "ERROR")}");
        }
    }

    private static void SaveFiles(List<Row> rows)
    {
        var csv = new StringBuilder("escenario,n,pivote,omitido,tiempo_ms,ticks,comparaciones,intercambios,verificado,array_sort_ms\n");
        var md = new StringBuilder("| Escenario | n | Pivote | Tiempo (ms) | Ticks | Comparaciones | Intercambios | Array.Sort (ms) |\n|---|---:|---|---:|---:|---:|---:|---:|\n");
        foreach (var r in rows)
        {
            csv.AppendLine(string.Join(',', r.Scenario, r.N, r.Pivot.DisplayName(), r.Skipped, r.Ms.ToString("F4"), r.Ticks, r.Comparisons, r.Swaps, r.Ok, r.RefMs.ToString("F4")));
            md.AppendLine(r.Skipped
                ? $"| {r.Scenario} | {r.N:N0} | {r.Pivot.DisplayName()} | omitido (O(n²)) | – | – | – | {r.RefMs:F4} |"
                : $"| {r.Scenario} | {r.N:N0} | {r.Pivot.DisplayName()} | {r.Ms:F4} | {r.Ticks:N0} | {r.Comparisons:N0} | {r.Swaps:N0} | {r.RefMs:F4} |");
        }
        File.WriteAllText("benchmark_results.csv", csv.ToString(), Encoding.UTF8);
        File.WriteAllText("benchmark_results.md", md.ToString(), Encoding.UTF8);
        Console.WriteLine($"Resultados guardados en: {Path.GetFullPath("benchmark_results.csv")}");
        Console.WriteLine($"                         {Path.GetFullPath("benchmark_results.md")} (tabla lista para el README)");
    }

    private static void Banner()
    {
        Console.WriteLine("==============================================================");
        Console.WriteLine("  QUICKSORT - Benchmark en consola (.NET 10)");
        Console.WriteLine("  TecNM Campus Monclova · Estructura de Datos");
        Console.WriteLine("==============================================================\n");
    }

    private static void Section(string title)
    {
        Console.WriteLine(title);
        Console.WriteLine(new string('=', title.Length));
    }
}
