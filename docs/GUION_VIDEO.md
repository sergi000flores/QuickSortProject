# Guion del video (18:45 · límite del proyecto: 15–20 min)

Graba en **1080p o más**, con micrófono cercano. Alterna entre la **presentación (PDF/PPTX)**, **Visual Studio** y la **app / consola**. Habla con calma: ~130 palabras por minuto. Los tiempos son una guía.

## Descripción de YouTube (pegar tal cual, con capítulos)

```
Quicksort en C# .NET 10: teoría, código y benchmark
Proyecto final de Estructura de Datos · Ing. en Informática · TecNM Campus Monclova

00:00 Portada e introducción
01:30 Fundamento teórico y diagramas
06:15 Casos de uso y recomendaciones
08:30 Complejidad algorítmica (Big O)
11:00 Explicación del código en C# .NET 10
14:15 Demostración en vivo y benchmark
17:45 Conclusiones

Repositorio: <enlace de GitHub>
```
Publica el video como **Público** o **No listado** según indique la plataforma (aquí piden "Público y Listado": déjalo en *Público*).

---

## 00:00 – 01:30 · Portada e introducción (diapositivas 1–2)
**En pantalla:** portada, luego "Objetivo y contenido".
> "Hola, soy **[tu nombre]**, alumno de **Ingeniería en Informática** del **TecNM Campus Monclova**. Esta es mi exposición de **Estructura de Datos** y el algoritmo que me tocó es **Quicksort**. En este video voy a explicar cómo funciona paso a paso, cuándo conviene usarlo, su complejidad con notación Big O, cómo lo implementé en C# con .NET 10 y, al final, una demostración con una aplicación de Windows Forms y un benchmark en consola para comprobar la teoría con datos reales."

## 01:30 – 06:15 · Fundamento teórico y diagramas (diapositivas 3–6)
**Diapositiva 3 (1:00):**
> "Quicksort es un algoritmo de ordenamiento por comparación que usa la estrategia **divide y vencerás**. Elige un elemento llamado **pivote**, reorganiza la lista para que los menores queden a un lado y los mayores al otro, deja el pivote en su lugar definitivo y repite el proceso en cada lado. Sobre sus propiedades: **sí es in-place**, porque ordena en el mismo arreglo; **no es estable**, porque los intercambios pueden cambiar el orden de elementos iguales; y **es recursivo**."

**Diapositiva 4 – diagrama de flujo (1:15):**
> "Este es el diagrama de la partición. Dejo el pivote en la última posición, `i` empieza en `lo − 1` y `j` en `lo`. Mientras `j` sea menor que `hi`, comparo `a[j]` con el pivote: si es menor o igual, avanzo `i` e intercambio `i` con `j`; si no, solo avanzo `j`. Al terminar, intercambio el pivote con la posición `i + 1`, y esa posición es su lugar definitivo."

**Diapositiva 5 – ejemplo (1:30):** recorre la tabla fila por fila.
> "Usemos la lista 7, 2, 1, 6, 8, 5, 3, 4 con pivote 4. j=0: 7 no es ≤ 4, no pasa nada. j=1: 2 sí; `i` pasa a 0 e intercambio posiciones 0 y 1. j=2: 1 sí; `i` pasa a 1 e intercambio 1 y 2. Los valores 6, 8 y 5 son mayores, no se mueven. j=6: 3 sí; `i` pasa a 2 e intercambio 2 y 6. Al final el pivote va a la posición 3: la lista queda 2, 1, 3, **4**, 8, 5, 7, 6. Todo lo de la izquierda es menor y todo lo de la derecha es mayor."

**Diapositiva 6 – árbol de llamadas (0:45):**
> "Ahora repito el mismo proceso en [2, 1, 3] y en [8, 5, 7, 6]. Cada nodo del árbol es una sublista; los nodos verdes son el caso base, con cero o un elemento. Los pivotes ya colocados no se vuelven a procesar."

*(Opcional: muestra 20 segundos de la pestaña "Paso a paso" de la app con esta misma lista.)*

## 06:15 – 08:30 · Casos de uso y recomendaciones (diapositivas 7–8)
**Diapositiva 7 (0:45):**
> "El pivote se puede elegir de varias formas: primer o último elemento, que es lo más simple; aleatorio, que hace muy improbable el peor caso; y **mediana de tres**, que toma el primero, el del medio y el último, y elige el valor intermedio. En mi ejemplo usé el último elemento."

**Diapositiva 8 (1:30):**
> "Quicksort **conviene** cuando los datos están en memoria, son aleatorios y la memoria auxiliar es limitada. Hay que **tener cuidado** si se necesita estabilidad, si hay muchísimos elementos repetidos, o si los datos ya vienen ordenados o invertidos y el pivote es fijo: ahí cae en el peor caso. En esos casos conviene mediana de tres o pivote aleatorio. Para conjuntos muy pequeños, la ventaja es poca."

## 08:30 – 11:00 · Complejidad Big O (diapositivas 9–11)
**Diapositiva 9 (0:45):**
> "El **mejor caso** es Ω(n log n), cuando el pivote divide la lista por la mitad. El **caso promedio** es Θ(n log n) con datos aleatorios. El **peor caso** es O(n²), cuando el pivote es siempre el mínimo o el máximo. El espacio auxiliar es O(log n) por la pila de recursión."

**Diapositiva 10 (1:00):**
> "Matemáticamente, en el mejor caso `T(n) = 2T(n/2) + n`: la altura es log₂ n y cada nivel hace unas n comparaciones, así que el total es n log n. En el peor caso `T(n) = T(n−1) + n`: una sublista queda vacía y la otra tiene n−1, así que sumo (n−1) + (n−2) + … + 1, que es n(n−1)/2, es decir O(n²). Lo verifiqué: con 10,000 datos ordenados y pivote al final, el programa contó exactamente 49,995,000 comparaciones."

**Diapositiva 11 (0:45):**
> "Para que la pila sea O(log n) incluso en el peor caso, recurro solo sobre la parte más pequeña y itero sobre la grande. Sin eso, 100,000 datos ordenados serían 100,000 llamadas anidadas y podría haber un desbordamiento de pila."

## 11:00 – 14:15 · Código en C# .NET 10 (diapositivas 12–13 + Visual Studio)
**Diapositiva 13 (0:30):** muestra la arquitectura.
> "La solución tiene tres proyectos: **QuickSort.Core**, una biblioteca con el algoritmo; la **consola** para el benchmark; y **Windows Forms** para la parte visual. Ambas aplicaciones usan el mismo Core."

**En Visual Studio – `QuickSorter.cs` (2:30):**
1. *Genericidad:* "El método es `Sort<T>` con la restricción `where T : IComparable<T>`. Por eso el mismo código ordena `int`, `double`, `char` y `string`. También hay una sobrecarga con un delegado `Comparison<T>`."
2. *Dirección:* "Para alternar entre ascendente y descendente no duplico el algoritmo: elijo el delegado de comparación. Ascendente compara `a` con `b`; descendente compara al revés, `b` con `a`."
3. *Métricas:* "Todas las comparaciones pasan por `Cmp()` y todos los intercambios por `Swap()`, que incrementan los contadores. El tiempo se mide con `Stopwatch.GetTimestamp()` alrededor de la ejecución."
4. *Partición:* "`Partition` elige el pivote con `ChoosePivot`, lo deja al final, recorre con `j` y devuelve la posición final."
5. *Recursión:* "En `Sort` recurro sobre la parte menor y sigo en bucle con la mayor."
6. *Restricción cumplida:* "No uso `Array.Sort`, `List.Sort` ni `OrderBy` para ordenar; `Array.Sort` solo valida el resultado en el benchmark."

## 14:15 – 17:45 · Demostración en vivo y benchmark (diapositivas 14–17 + apps)
**Windows Forms (1:30):**
- Enteros ascendente → cambia a **descendente** (muestra que se reordena la misma lista).
- Decimales (double) ascendente y descendente.
- Caracteres (char): letras A→Z y Z→A.
- Texto (string): palabras alfabéticamente y al revés.
- Muestra "Resultado y métricas": tiempo, comparaciones, intercambios y "verificación correcta".
- Cambia el pivote a **mediana de tres** y muestra la tabla comparativa de las 4 estrategias.

**Consola (2:00):** ejecuta `dotnet run -c Release --project src/QuickSort.Benchmark`.
> "El benchmark prueba tamaños de 100 a 100,000 elementos en tres escenarios: aleatorio, ordenado e invertido, con tres estrategias de pivote. Cada resultado se verifica contra `Array.Sort`, solo como referencia. Fíjense: con datos ordenados y pivote al último, el número de comparaciones es n(n−1)/2; con mediana de tres baja drásticamente. En aleatorio, la columna `comparaciones / (n log₂ n)` se mantiene casi constante, que es el comportamiento n log n. Los casos O(n²) grandes se omiten para no esperar minutos."

## 17:45 – 18:45 · Conclusiones (diapositivas 18–19)
> "Como conclusión: Quicksort es muy eficiente en promedio, Θ(n log n), y ordena en el lugar. El pivote decide su rendimiento: con el último elemento, una lista ordenada de 10,000 elementos hizo 49,995,000 comparaciones; con mediana de tres, solo 125,439. Los resultados del benchmark coinciden con la teoría Big O. Y el mismo código genérico ordena enteros, decimales, caracteres y texto, en ambos sentidos. Gracias por su atención; el código y la presentación están en el repositorio de GitHub."

---
### Antes de grabar
- Ejecuta el benchmark en **Release** y pega `benchmark_results.md` en el README y los tiempos en la diapositiva 17.
- Si tus números de aleatorio difieren un poco de la presentación (±2 %), es normal: usa los tuyos al comentar.
- Cierra notificaciones, usa un tema claro y aumenta el zoom de Visual Studio (120–150 %).
- Cronometra: debe quedar entre 15 y 20 minutos.
