#!/usr/bin/env bash
# Crea un historial de commits ordenado. Ejecutar UNA vez desde la raíz del proyecto.
# Usa tu identidad de Git (git config user.name / user.email).
set -e
git init -b main
c() { git add "${@:2}"; git commit -m "$1"; }
c "chore: estructura de la solución y .gitignore" QuickSortProject.sln .gitignore
c "feat(core): enumeraciones de orden y pivote, y métricas" src/QuickSort.Core/QuickSort.Core.csproj src/QuickSort.Core/Enums.cs src/QuickSort.Core/SortMetrics.cs
c "feat(core): Quicksort genérico con contadores y Stopwatch" src/QuickSort.Core/QuickSorter.cs
c "feat(core): trazador paso a paso para la interfaz" src/QuickSort.Core/QuickSortTracer.cs
c "feat(benchmark): aplicación de consola con escenarios y CSV" src/QuickSort.Benchmark
c "feat(winforms): proyecto base y panel de dibujo" src/QuickSort.WinForms/QuickSort.WinForms.csproj src/QuickSort.WinForms/Program.cs src/QuickSort.WinForms/ArrayPanel.cs
c "feat(winforms): interfaz, orden, pivotes y resultados" src/QuickSort.WinForms/Form1.cs src/QuickSort.WinForms/Form1.Designer.cs
c "docs: presentación, guion del video e imágenes" docs
c "docs: README con instrucciones y resultados" README.md scripts
git log --oneline
