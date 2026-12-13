# Benchmark: string concatenation vs StringBuilder

Run on my own machine with:

```
dotnet run -c Release -- benchmark
```

## BenchmarkDotNet Results

```
BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10248)
Intel Core i7-14700HX 2.30GHz, 1 CPU, 28 logical and 20 physical cores
Memory: 15.71 GB Total, 4.72 GB Available
.NET SDK 10.0.404
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
GC: Concurrent Workstation
```

| Method                     | Iterations | Mean               | Error             | StdDev              | Median             | Allocated      |
|--------------------------- |----------- |-------------------:|------------------:|--------------------:|-------------------:|---------------:|
| StringConcatenation        | 100        |         2,794.8 ns |          24.15 ns |            21.41 ns |         2,795.6 ns |       81.21 KB |
| StringBuilderConcatenation | 100        |           221.5 ns |           2.43 ns |             2.27 ns |           221.0 ns |        4.08 KB |
| StringConcatenation        | 1000       |       228,381.0 ns |       3,049.72 ns |         2,546.65 ns |       227,790.7 ns |     7843.71 KB |
| StringBuilderConcatenation | 1000       |         1,581.4 ns |          17.35 ns |            15.38 ns |         1,585.1 ns |       32.35 KB |
| StringConcatenation        | 10000      |   102,850,084.8 ns |   5,232,500.37 ns |    15,180,433.46 ns |   108,393,533.3 ns |   781671.51 KB |
| StringBuilderConcatenation | 10000      |        97,679.4 ns |       6,771.86 ns |        19,966.98 ns |       108,742.3 ns |      314.26 KB |
| StringConcatenation        | 100000     | 9,920,116,108.2 ns | 598,803,631.45 ns | 1,746,738,426.25 ns | 9,095,944,000.0 ns | 78136579.52 KB |
| StringBuilderConcatenation | 100000     |       653,645.0 ns |       5,622.77 ns |         4,695.27 ns |       653,438.8 ns |     3133.37 KB |

## Comparison between string and StringBuilder

StringBuilder was faster in every single case, and the gap grew enormously with the loop size:

- 100 iterations: 221.5 ns (StringBuilder) vs 2,794.8 ns (string) — about 12.6x faster.
- 1,000 iterations: 1,581.4 ns vs 228,381.0 ns — about 144x faster.
- 10,000 iterations: 97,679.4 ns vs 102,850,084.8 ns (about 102.85 ms) — about 1,053x faster.
- 100,000 iterations: 653,645.0 ns (about 0.65 ms) vs 9,920,116,108.2 ns (about 9.92 s) — about 15,176x faster.

So with 100 iterations the difference is already visible but small, while at 100,000 iterations the string version takes seconds and the StringBuilder version is still under a millisecond.

## Memory Allocation Observations

The Allocated column tells the same story even more clearly:

- 100 iterations: 81.21 KB with string vs 4.08 KB with StringBuilder.
- 1,000 iterations: 7,843.71 KB (about 7.7 MB) vs 32.35 KB.
- 10,000 iterations: 781,671.51 KB (about 763 MB) vs 314.26 KB.
- 100,000 iterations: 78,136,579.52 KB (about 74.5 GB) vs 3,133.37 KB (about 3 MB).

The string version allocates thousands of times more memory, and that is what drives the garbage collector work seen in the Gen0/Gen1/Gen2 columns.

## Analysis Questions

### Which approach was faster with 100 iterations?

StringBuilder: 221.5 ns against 2,794.8 ns for normal string concatenation, so about 12.6 times faster even at this small size.

### Which approach was faster with 100,000 iterations?

Still StringBuilder, and by a huge margin: 653,645.0 ns (about 0.65 ms) against 9,920,116,108.2 ns (about 9.92 seconds), which is roughly 15,000 times faster.

### Which approach allocated more memory?

Normal string concatenation allocated far more: 78,136,579.52 KB (about 74.5 GB) at 100,000 iterations against 3,133.37 KB (about 3 MB) for StringBuilder. The same pattern holds at every size, starting from 81.21 KB vs 4.08 KB at 100 iterations.

### What happened to string concatenation performance as the loop size increased?

It got worse much faster than the loop grew. The mean went from 2,794.8 ns at 100 iterations to 228,381.0 ns at 1,000 (about 82x more time for 10x more work), to 102,850,084.8 ns at 10,000, and to about 9.92 seconds at 100,000. That is not linear growth; it is closer to quadratic, because every append copies everything that was built before it.

### Why does repeated string concatenation create additional allocations?

A string in C# is immutable: once it is created, its contents cannot change. Every `result += text` therefore creates a brand new string containing the old characters plus the new ones, and copies all of them. The old string becomes garbage. In a loop of N iterations that means N new strings and roughly N²/2 characters copied, plus a large amount of garbage for the GC to collect.

### Why does StringBuilder usually perform better when text is repeatedly appended?

StringBuilder keeps an internal mutable buffer of characters (in .NET it is a chain of memory chunks) and appends into it, adding a new chunk only when it runs out of room. Appending is therefore cheap on average, and there is no new object per append, so allocations and copying drop dramatically. That is exactly what the numbers show: about 3 MB allocated at 100,000 iterations instead of about 74.5 GB.

### Is StringBuilder always better than normal string operations? Explain.

No. StringBuilder is better specifically for repeated appending in a loop or when the final size is unknown. For a fixed, small number of pieces, plain concatenation (or interpolation) is simpler and fast enough, and at 100 iterations the absolute difference is only a few microseconds. StringBuilder also costs an extra object and a `ToString()` call at the end, so using it for two or three pieces is unnecessary. The right rule is to pick StringBuilder when the number of appends grows with the data, not by default.
