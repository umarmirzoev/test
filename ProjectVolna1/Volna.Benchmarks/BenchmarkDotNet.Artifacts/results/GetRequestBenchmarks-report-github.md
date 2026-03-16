```

BenchmarkDotNet v0.14.0, Windows 11 (10.0.26200.7840)
13th Gen Intel Core i5-13420H, 1 CPU, 12 logical and 8 physical cores
.NET SDK 9.0.306
  [Host] : .NET 9.0.10 (9.0.1025.47515), X64 RyuJIT AVX2


```
| Method        | DatasetSize | Mean | Error |
|-------------- |------------ |-----:|------:|
| **GetCategories** | **100**         |   **NA** |    **NA** |
| GetBrands     | 100         |   NA |    NA |
| GetBanners    | 100         |   NA |    NA |
| **GetCategories** | **1000**        |   **NA** |    **NA** |
| GetBrands     | 1000        |   NA |    NA |
| GetBanners    | 1000        |   NA |    NA |
| **GetCategories** | **10000**       |   **NA** |    **NA** |
| GetBrands     | 10000       |   NA |    NA |
| GetBanners    | 10000       |   NA |    NA |

Benchmarks with issues:
  GetRequestBenchmarks.GetCategories: DefaultJob [DatasetSize=100]
  GetRequestBenchmarks.GetBrands: DefaultJob [DatasetSize=100]
  GetRequestBenchmarks.GetBanners: DefaultJob [DatasetSize=100]
  GetRequestBenchmarks.GetCategories: DefaultJob [DatasetSize=1000]
  GetRequestBenchmarks.GetBrands: DefaultJob [DatasetSize=1000]
  GetRequestBenchmarks.GetBanners: DefaultJob [DatasetSize=1000]
  GetRequestBenchmarks.GetCategories: DefaultJob [DatasetSize=10000]
  GetRequestBenchmarks.GetBrands: DefaultJob [DatasetSize=10000]
  GetRequestBenchmarks.GetBanners: DefaultJob [DatasetSize=10000]
