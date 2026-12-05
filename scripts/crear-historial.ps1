# Crea un historial de commits ordenado. Ejecutar UNA vez desde la raíz del proyecto (PowerShell).
# Usa tu identidad de Git (git config user.name / user.email).
$ErrorActionPreference = "Stop"
git init -b main
function Commit($msg, [string[]]$paths) { git add $paths; git commit -m $msg }
Commit "chore: estructura de la solución y .gitignore" @("QuickSortProject.sln", ".gitignore")
Commit "feat(core): enumeraciones de orden y pivote, y métricas" @("src/QuickSort.Core/QuickSort.Core.csproj", "src/QuickSort.Core/Enums.cs", "src/QuickSort.Core/SortMetrics.cs")
Commit "feat(core): Quicksort genérico con contadores y Stopwatch" @("src/QuickSort.Core/QuickSorter.cs")
Commit "feat(core): trazador paso a paso para la interfaz" @("src/QuickSort.Core/QuickSortTracer.cs")
Commit "feat(benchmark): aplicación de consola con escenarios y CSV" @("src/QuickSort.Benchmark")
Commit "feat(winforms): proyecto base y panel de dibujo" @("src/QuickSort.WinForms/QuickSort.WinForms.csproj", "src/QuickSort.WinForms/Program.cs", "src/QuickSort.WinForms/ArrayPanel.cs")
Commit "feat(winforms): interfaz, orden, pivotes y resultados" @("src/QuickSort.WinForms/Form1.cs", "src/QuickSort.WinForms/Form1.Designer.cs")
Commit "docs: presentación, guion del video e imágenes" @("docs")
Commit "docs: README con instrucciones y resultados" @("README.md", "scripts")
git log --oneline
