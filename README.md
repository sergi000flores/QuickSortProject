# Quicksort — Análisis y Benchmarking (C# .NET 10)

Proyecto final de **Estructura de Datos** · Ing. en Informática · **TecNM Campus Monclova**
Algoritmo asignado: **Quicksort** (ordenamiento rápido).

- 🎬 Video (YouTube): _pega aquí el enlace_
- 📄 Presentación (PDF): [`docs/Presentacion_Quicksort_TecNM.pdf`](docs/Presentacion_Quicksort_TecNM.pdf)

## ¿Qué contiene?

Una solución de Visual Studio con tres proyectos (.NET 10):

| Proyecto | Tipo | Descripción |
|---|---|---|
| `QuickSort.Core` | Biblioteca de clases | Quicksort genérico implementado **desde cero**, con orden ascendente/descendente, 4 estrategias de pivote y métricas exactas (comparaciones, intercambios y tiempo con `Stopwatch`). |
| `QuickSort.Benchmark` | Aplicación de consola | Benchmark con volúmenes masivos (100 a 100,000 elementos), 3 escenarios (aleatorio, ordenado, invertido) y exportación a CSV/Markdown. |
| `QuickSort.WinForms` | Windows Forms | Interfaz para generar o cargar datos, ver la lista original vs. ordenada, el paso a paso del algoritmo y los resultados de tiempo y operaciones. |

![Arquitectura](docs/img/arquitectura.png)

### Requisitos cumplidos

- **Implementación propia:** no se usa `Array.Sort()`, `List<T>.Sort()`, `OrderBy()` ni librerías externas para ordenar. `Array.Sort` aparece únicamente en la validación y comparación de tiempos del benchmark y de la app (referencia).
- **Genérico:** `where T : IComparable<T>` (y una sobrecarga con `Comparison<T>`). Probado con `int`, `double`, `char` y `string`.
- **Dirección:** `SortOrder.Ascending` (0→9, A→Z) y `SortOrder.Descending` (9→0, Z→A).
- **Métricas:** contadores exactos de comparaciones e intercambios + `System.Diagnostics.Stopwatch`.

## Cómo ejecutar

Requisitos: **.NET 10 SDK** (Windows para la app de Windows Forms). Visual Studio 2022/2026 o la CLI de .NET.

```bash
# Benchmark en consola (usar Release para tiempos reales)
dotnet run -c Release --project src/QuickSort.Benchmark
dotnet run -c Release --project src/QuickSort.Benchmark -- --quick            # hasta 10,000 elementos
dotnet run -c Release --project src/QuickSort.Benchmark -- --full-quadratic   # no omite los casos O(n²) grandes

# Aplicación de Windows Forms
dotnet run --project src/QuickSort.WinForms
```

En Visual Studio: abrir `QuickSortProject.sln`, elegir el proyecto de inicio y presionar **F5**.

## Uso de la aplicación de Windows Forms

1. Elige el **tipo de dato** (int, double, char, string), el **orden** y la **estrategia de pivote**.
2. Genera datos aleatorios, **carga un archivo** `.txt`/`.csv` o escribe tus propios datos.
3. Pestaña **Paso a paso** (hasta 40 elementos): cada comparación e intercambio explicado, con `i`, `j` y el pivote marcados.
4. Pestaña **Resultado y métricas**: lista original vs. ordenada, tiempo (ms y ticks), comparaciones, intercambios, verificación contra `Array.Sort` y comparativa de las 4 estrategias de pivote con la misma lista.

> 📸 **Capturas de pantalla** (agrégalas en `docs/img/` y descomenta):
>
> `<!-- ![Paso a paso](docs/img/winforms-paso-a-paso.png) -->`
> `<!-- ![Resultados](docs/img/winforms-resultados.png) -->`
> `<!-- ![Benchmark en consola](docs/img/consola-benchmark.png) -->`

## El algoritmo

| Propiedad | Quicksort |
|---|---|
| In-place | Sí (solo usa la pila de llamadas) |
| Estable | No |
| Recursivo | Sí (se recurre sobre la parte menor y se itera sobre la mayor: pila O(log n)) |
| Partición | Lomuto (pivote al final) |

![Diagrama de flujo de la partición](docs/img/flujo-particion.png)

### Complejidad

| Caso | Notación | Complejidad |
|---|---|---|
| Mejor | Ω | Ω(n log n) |
| Promedio | Θ | Θ(n log n) |
| Peor | O | O(n²) |
| Espacio auxiliar | — | O(log n) |

- Mejor/promedio: `T(n) = 2T(n/2) + Θ(n)` → Θ(n log n).
- Peor caso: `T(n) = T(n−1) + Θ(n)` → n(n−1)/2 → Θ(n²) (por ejemplo, lista ya ordenada con el último elemento como pivote).

## Resultados del benchmark

### Conteo de operaciones (valores de referencia)

Comparaciones e intercambios son independientes del equipo. Para ordenado e invertido los valores son **exactos**; para aleatorio dependen de la semilla (±2 %).

| Escenario | n | Pivote | Comparaciones | Intercambios | Comp / (n·log₂n) |
|---|---:|---|---:|---:|---:|
| Aleatorio | 1,000 | Último elemento | 10,245 | 4,882 | 1.03 |
| Aleatorio | 1,000 | Mediana de tres | 10,823 | 5,256 | 1.09 |
| Aleatorio | 1,000 | Aleatoria | 11,427 | 5,686 | 1.15 |
| Aleatorio | 10,000 | Último elemento | 159,940 | 78,326 | 1.20 |
| Aleatorio | 10,000 | Mediana de tres | 146,438 | 70,690 | 1.10 |
| Aleatorio | 10,000 | Aleatoria | 157,503 | 73,059 | 1.19 |
| Aleatorio | 100,000 | Último elemento | 2,092,558 | 882,744 | 1.26 |
| Aleatorio | 100,000 | Mediana de tres | 1,857,507 | 836,377 | 1.12 |
| Aleatorio | 100,000 | Aleatoria | 2,002,333 | 998,149 | 1.21 |
| Ordenado | 1,000 | Último elemento | 499,500 | 0 | 50.12 |
| Ordenado | 1,000 | Mediana de tres | 9,009 | 1,022 | 0.90 |
| Ordenado | 1,000 | Aleatoria | 10,597 | 994 | 1.06 |
| Ordenado | 10,000 | Último elemento | 49,995,000 | 0 | 376.25 |
| Ordenado | 10,000 | Mediana de tres | 125,439 | 11,808 | 0.94 |
| Ordenado | 10,000 | Aleatoria | 147,442 | 9,942 | 1.11 |
| Ordenado | 100,000 | Último elemento | omitido (O(n²), n(n−1)/2 = 4,999,950,000) | – | – |
| Ordenado | 100,000 | Mediana de tres | 1,600,016 | 131,070 | 0.96 |
| Ordenado | 100,000 | Aleatoria | 2,059,138 | 99,908 | 1.24 |
| Invertido | 1,000 | Último elemento | 499,500 | 500 | 50.12 |
| Invertido | 1,000 | Mediana de tres | 15,773 | 9,084 | 1.58 |
| Invertido | 1,000 | Aleatoria | 11,185 | 4,874 | 1.12 |
| Invertido | 10,000 | Último elemento | 49,995,000 | 5,000 | 376.25 |
| Invertido | 10,000 | Mediana de tres | 239,905 | 140,544 | 1.81 |
| Invertido | 10,000 | Aleatoria | 152,893 | 65,640 | 1.15 |
| Invertido | 100,000 | Último elemento | omitido (O(n²), n(n−1)/2 = 4,999,950,000) | – | – |
| Invertido | 100,000 | Mediana de tres | 3,233,393 | 1,913,232 | 1.95 |
| Invertido | 100,000 | Aleatoria | 2,019,666 | 848,632 | 1.22 |

![Comparaciones vs tamaño](docs/img/bench-comparaciones.png)
![Escenarios](docs/img/bench-escenarios.png)

### Tiempos medidos en mi equipo

> ⏱ **Completar:** ejecuta `dotnet run -c Release --project src/QuickSort.Benchmark` y pega aquí el contenido de `benchmark_results.md` (incluye tiempo en ms, ticks, comparaciones, intercambios y el tiempo de `Array.Sort` como referencia).
>
> Equipo: _CPU / RAM / sistema operativo_.

### Conclusión

La razón `comparaciones / (n·log₂n)` se mantiene casi constante (≈ 1.0–1.3) con datos aleatorios y con mediana de tres: comportamiento Θ(n log n). Con datos ordenados o invertidos y pivote al final, las comparaciones igualan n(n−1)/2 (O(n²)); la mediana de tres lo evita (125,439 comparaciones para n = 10,000 ordenado, contra 49,995,000).

## Estructura del repositorio

```
QuickSortProject.sln
src/
  QuickSort.Core/        biblioteca (algoritmo, métricas, trazador)
  QuickSort.Benchmark/   consola
  QuickSort.WinForms/    interfaz gráfica
docs/                    presentación, guion del video, imágenes
scripts/                 historial de commits sugerido
```

## Referencias

- Hoare, C. A. R. (1962). *Quicksort*. The Computer Journal, 5(1), 10–16.
- Cormen, Leiserson, Rivest y Stein. *Introduction to Algorithms*.
