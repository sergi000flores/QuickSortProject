using System.Globalization;
using QuickSort.Core;
using SortOrder = QuickSort.Core.SortOrder;

namespace QuickSort.WinForms;

public partial class Form1 : Form
{
    private enum DataKind { Entero, Decimal, Caracter, Texto }

    private const int MaxItems = 100_000;      // tamaño máximo del conjunto de datos
    private const int MaxSteps = 40;           // el paso a paso solo se genera con listas pequeñas
    private const int MaxListText = 5_000;     // elementos que se muestran en los cuadros de texto
    private const int MaxCompare = 5_000;      // la comparativa de las 4 estrategias se hace hasta este tamaño

    private static readonly string[] Words =
    {
        "manzana", "pera", "uva", "sandía", "melón", "kiwi", "mango", "fresa", "limón", "naranja",
        "durazno", "papaya", "cereza", "piña", "plátano", "guayaba", "tuna", "ciruela", "coco", "lima"
    };

    private readonly Random _rng = new();
    private readonly Font _boldFont = new("Segoe UI", 11f, FontStyle.Bold);
    private DataKind _kind = DataKind.Entero;
    private SortOrder _order = SortOrder.Ascending;
    private PivotStrategy _strategy = PivotStrategy.Last;
    private TraceResult? _trace;
    private Action? _rerun;
    private int _stepIndex;
    private bool _ready, _updatingList, _keepTab;

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        _ready = true;
        UpdateHint();
        UpdateInterval();
        GenerateRandom();
    }

    // ================================================================ opciones

    private void TypeRadio_CheckedChanged(object? sender, EventArgs e)
    {
        if (!_ready || sender is not RadioButton rb || !rb.Checked) return;
        _kind = rb == rbInt ? DataKind.Entero
              : rb == rbDouble ? DataKind.Decimal
              : rb == rbChar ? DataKind.Caracter
              : DataKind.Texto;
        UpdateHint();
        GenerateRandom();
    }

    private void OrderRadio_CheckedChanged(object? sender, EventArgs e)
    {
        if (!_ready || sender is not RadioButton rb || !rb.Checked) return;
        _order = rb == rbAsc ? SortOrder.Ascending : SortOrder.Descending;
        RerunSameData();
    }

    private void PivotRadio_CheckedChanged(object? sender, EventArgs e)
    {
        if (!_ready || sender is not RadioButton rb || !rb.Checked) return;
        _strategy = rb == rbPivFirst ? PivotStrategy.First
                  : rb == rbPivLast ? PivotStrategy.Last
                  : rb == rbPivRandom ? PivotStrategy.Random
                  : PivotStrategy.MedianOfThree;
        RerunSameData();
    }

    // Al cambiar orden o pivote se vuelve a ordenar la MISMA lista para poder comparar.
    private void RerunSameData()
    {
        _keepTab = true;
        _rerun?.Invoke();
        _keepTab = false;
    }

    private void UpdateHint()
    {
        lblHint.Text = _kind switch
        {
            DataKind.Entero => "Datos propios (separados por coma, espacio o salto de línea): 7, 2, 9, 4, 1, 8, 5",
            DataKind.Decimal => "Datos propios: 3.5, 1.2, 9.9, 0.4   (también acepta coma decimal si usas espacios o saltos de línea)",
            DataKind.Caracter => "Datos propios (un carácter cada uno): d, a, c, b   — o una palabra: se separa en letras",
            _ => "Datos propios (palabras): pera, manzana, uva, kiwi"
        };
    }

    // ================================================================ obtener datos

    private void btnGenerate_Click(object? sender, EventArgs e) => GenerateRandom();

    private void GenerateRandom()
    {
        int n = (int)nudCount.Value;
        switch (_kind)
        {
            case DataKind.Entero:
                {
                    int max = n <= 30 ? 100 : 1_000_000;
                    Run(Enumerable.Range(0, n).Select(k => _rng.Next(1, max)).ToArray(), x => x.ToString(), "int (enteros)");
                    break;
                }
            case DataKind.Decimal:
                Run(Enumerable.Range(0, n).Select(k => Math.Round(_rng.NextDouble() * 100, 2)).ToArray(),
                    x => x.ToString("0.##", CultureInfo.CurrentCulture), "double (decimales)");
                break;
            case DataKind.Caracter:
                Run(Enumerable.Range(0, n).Select(k => (char)('A' + _rng.Next(26))).ToArray(), x => x.ToString(), "char (caracteres)");
                break;
            default:
                Run(RandomWords(n), x => x, "string (palabras)");
                break;
        }
    }

    private string[] RandomWords(int n)
    {
        var result = new string[n];
        if (n <= Words.Length)
        {
            var pool = (string[])Words.Clone();                       // mezcla Fisher-Yates (sin LINQ)
            for (int i = pool.Length - 1; i > 0; i--)
            {
                int j = _rng.Next(i + 1);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }
            Array.Copy(pool, result, n);
        }
        else
        {
            for (int i = 0; i < n; i++)
            {
                int len = _rng.Next(3, 9);
                var chars = new char[len];
                for (int c = 0; c < len; c++) chars[c] = (char)('a' + _rng.Next(26));
                result[i] = new string(chars);
            }
        }
        return result;
    }

    private void btnManual_Click(object? sender, EventArgs e) => LoadFromText(txtManual.Text);

    private void btnLoad_Click(object? sender, EventArgs e)
    {
        if (openFileDialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            string text = File.ReadAllText(openFileDialog.FileName);
            LoadFromText(text);
        }
        catch (IOException ex)
        {
            MessageBox.Show(ex.Message, "No se pudo leer el archivo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadFromText(string text)
    {
        var tokens = text.Split(new[] { ',', ';', '\r', '\n', '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (_kind == DataKind.Caracter)
            tokens = tokens.SelectMany(t => t.Select(ch => ch.ToString())).ToArray();   // cada carácter es un elemento

        if (tokens.Length < 2 || tokens.Length > MaxItems)
        {
            MessageBox.Show($"Escribe o carga entre 2 y {MaxItems:N0} datos.", "Datos propios",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        nudCount.Value = tokens.Length;

        switch (_kind)
        {
            case DataKind.Entero:
                {
                    var v = new int[tokens.Length];
                    for (int k = 0; k < v.Length; k++)
                        if (!int.TryParse(tokens[k], NumberStyles.Integer, CultureInfo.CurrentCulture, out v[k]) &&
                            !int.TryParse(tokens[k], NumberStyles.Integer, CultureInfo.InvariantCulture, out v[k]))
                        { Bad(tokens[k], "un número entero"); return; }
                    Run(v, x => x.ToString(), "int (enteros)");
                    break;
                }
            case DataKind.Decimal:
                {
                    var v = new double[tokens.Length];
                    for (int k = 0; k < v.Length; k++)
                        if (!double.TryParse(tokens[k], NumberStyles.Float, CultureInfo.CurrentCulture, out v[k]) &&
                            !double.TryParse(tokens[k], NumberStyles.Float, CultureInfo.InvariantCulture, out v[k]))
                        { Bad(tokens[k], "un número decimal"); return; }
                    Run(v, x => x.ToString("0.##", CultureInfo.CurrentCulture), "double (decimales)");
                    break;
                }
            case DataKind.Caracter:
                {
                    var v = new char[tokens.Length];
                    for (int k = 0; k < v.Length; k++) v[k] = tokens[k][0];
                    Run(v, x => x.ToString(), "char (caracteres)");
                    break;
                }
            default:
                Run(tokens, x => x, "string (palabras)");
                break;
        }
    }

    private static void Bad(string token, string expected) =>
        MessageBox.Show($"No se pudo convertir \"{token}\" a {expected}.", "Dato no válido",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);

    // ================================================================ ejecutar y mostrar

    private void Run<T>(T[] data, Func<T, string> fmt, string typeName) where T : IComparable<T>
    {
        timerPlay.Stop();
        btnPlay.Text = "Reproducir";
        _rerun = () => Run(data, fmt, typeName);

        // 1) Ordenamiento real con métricas exactas (comparaciones, intercambios, Stopwatch)
        var work = (T[])data.Clone();
        var metrics = QuickSorter.Sort(work, _order, _strategy, _rng);

        // 2) Validación: Array.Sort se usa SOLO como referencia, nunca para ordenar
        var reference = (T[])data.Clone();
        Array.Sort(reference);
        if (_order == SortOrder.Descending) Array.Reverse(reference);
        bool ok = work.SequenceEqual(reference);

        // 3) Listas original vs ordenada
        txtOriginal.Text = ListText(data, fmt);
        txtSorted.Text = ListText(work, fmt);
        lblMetrics.Text =
            $"Tipo: {typeName}   ·   Orden: {_order.DisplayName()}   ·   Pivote: {_strategy.DisplayName()}   ·   n = {data.Length:N0}{Environment.NewLine}" +
            $"Tiempo (Stopwatch): {metrics.ElapsedMilliseconds:F4} ms  ({metrics.ElapsedTicks:N0} ticks){Environment.NewLine}" +
            $"Comparaciones: {metrics.Comparisons:N0}   ·   Intercambios: {metrics.Swaps:N0}{Environment.NewLine}" +
            $"Verificación contra Array.Sort (solo referencia): {(ok ? "CORRECTA" : "¡NO COINCIDE!")}";
        lblMetrics.ForeColor = ok ? Color.FromArgb(27, 36, 48) : Color.Firebrick;

        // 4) Paso a paso (solo listas pequeñas)
        if (data.Length <= MaxSteps)
        {
            _trace = QuickSortTracer.Trace(data, fmt, _order, _strategy, _rng);
            _updatingList = true;
            lstSteps.BeginUpdate();
            lstSteps.Items.Clear();
            for (int k = 0; k < _trace.Steps.Count; k++) lstSteps.Items.Add($"{k + 1}. {_trace.Steps[k].Title}");
            lstSteps.EndUpdate();
            _updatingList = false;
            ShowStep(0);
        }
        else
        {
            _trace = null;
            _updatingList = true;
            lstSteps.Items.Clear();
            _updatingList = false;
            arrayPanel.ShowItems(Array.Empty<string>(), null);
            lblStepTitle.Text = $"El paso a paso está disponible con hasta {MaxSteps} elementos";
            lblHeadline.Text = "";
            lblMessage.Text = $"Tienes {data.Length:N0} elementos. Revisa la pestaña «Resultado y métricas».";
            lblCounter.Text = "";
            btnFirst.Enabled = btnPrev.Enabled = btnNext.Enabled = btnLast.Enabled = btnPlay.Enabled = false;
        }

        // 5) Misma lista con las 4 estrategias de pivote
        FillComparison(data);

        if (!_keepTab) tabMain.SelectedTab = data.Length <= MaxSteps ? tabStep : tabFinal;
    }

    private static string ListText<T>(T[] items, Func<T, string> fmt)
    {
        int shown = Math.Min(items.Length, MaxListText);
        var parts = new string[shown];
        for (int i = 0; i < shown; i++) parts[i] = fmt(items[i]);
        string text = string.Join("  ", parts);
        return items.Length > shown ? text + $"{Environment.NewLine}… (se muestran {shown:N0} de {items.Length:N0})" : text;
    }

    private void FillComparison<T>(T[] data) where T : IComparable<T>
    {
        lvCompare.Items.Clear();
        if (data.Length > MaxCompare)
        {
            lblBest.Text = $"La comparativa de pivotes se calcula con hasta {MaxCompare:N0} elementos (con más datos usa el benchmark de consola).";
            return;
        }

        var results = new List<(PivotStrategy S, double Comps, double Swaps, double Ms)>();
        foreach (var s in new[] { PivotStrategy.First, PivotStrategy.Last, PivotStrategy.Random, PivotStrategy.MedianOfThree })
        {
            int runs = s == PivotStrategy.Random ? 10 : 1;       // la aleatoria se promedia
            double c = 0, w = 0, t = 0;
            for (int r = 0; r < runs; r++)
            {
                var m = QuickSorter.Sort((T[])data.Clone(), _order, s, _rng);
                c += m.Comparisons; w += m.Swaps; t += m.ElapsedMilliseconds;
            }
            results.Add((s, c / runs, w / runs, t / runs));
        }

        double best = results.Min(x => x.Comps);
        foreach (var r in results)
        {
            bool isBest = Math.Abs(r.Comps - best) < 1e-9;
            string avg = r.S == PivotStrategy.Random ? " (promedio de 10)" : "";
            var item = new ListViewItem(new[]
            {
                (isBest ? "★ " : "") + r.S.DisplayName() + avg,
                r.Comps.ToString(r.S == PivotStrategy.Random ? "N1" : "N0"),
                r.Swaps.ToString(r.S == PivotStrategy.Random ? "N1" : "N0"),
                r.Ms.ToString("F4")
            });
            if (isBest) { item.BackColor = Color.FromArgb(214, 235, 220); item.Font = _boldFont; }
            lvCompare.Items.Add(item);
        }

        var winners = results.Where(x => Math.Abs(x.Comps - best) < 1e-9).Select(x => x.S.DisplayName());
        lblBest.Text = $"Menos comparaciones para esta lista: {string.Join(" y ", winners)} ({best:N0}).{Environment.NewLine}" +
                       "Con listas ya ordenadas o invertidas, primer/último elemento caen en el peor caso O(n²).";
    }

    // ================================================================ paso a paso

    private void ShowStep(int index)
    {
        if (_trace == null) return;
        int count = _trace.Steps.Count;
        index = Math.Max(0, Math.Min(index, count - 1));
        _stepIndex = index;
        var s = _trace.Steps[index];

        arrayPanel.ShowItems(s.Items, s);
        lblStepTitle.Text = s.Title;
        lblHeadline.Text = s.Headline;
        lblMessage.Text = s.Message;
        lblCounter.Text = $"Paso {index + 1} de {count}   ·   Comparaciones: {s.Comparisons}   ·   Intercambios: {s.Swaps}";

        _updatingList = true;
        lstSteps.SelectedIndex = index;
        _updatingList = false;

        btnPlay.Enabled = true;
        btnFirst.Enabled = btnPrev.Enabled = index > 0;
        btnNext.Enabled = btnLast.Enabled = index < count - 1;

        if (index == count - 1 && timerPlay.Enabled)
        {
            timerPlay.Stop();
            btnPlay.Text = "Reproducir";
        }
    }

    private void btnFirst_Click(object? sender, EventArgs e) => ShowStep(0);
    private void btnPrev_Click(object? sender, EventArgs e) => ShowStep(_stepIndex - 1);
    private void btnNext_Click(object? sender, EventArgs e) => ShowStep(_stepIndex + 1);
    private void btnLast_Click(object? sender, EventArgs e) => ShowStep(int.MaxValue);
    private void btnResult_Click(object? sender, EventArgs e) => tabMain.SelectedTab = tabFinal;

    private void btnPlay_Click(object? sender, EventArgs e)
    {
        if (_trace == null) return;
        if (timerPlay.Enabled)
        {
            timerPlay.Stop();
            btnPlay.Text = "Reproducir";
            return;
        }
        if (_stepIndex >= _trace.Steps.Count - 1) ShowStep(0);
        timerPlay.Start();
        btnPlay.Text = "Pausar";
    }

    private void timerPlay_Tick(object? sender, EventArgs e) => ShowStep(_stepIndex + 1);
    private void trackSpeed_Scroll(object? sender, EventArgs e) => UpdateInterval();
    private void UpdateInterval() => timerPlay.Interval = 1600 - trackSpeed.Value * 150;

    private void lstSteps_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_updatingList || lstSteps.SelectedIndex < 0) return;
        ShowStep(lstSteps.SelectedIndex);
    }

    private void arrayPanel_Paint(object sender, PaintEventArgs e)
    {

    }
}
