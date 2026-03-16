using BenchmarkDotNet.Running;

BenchmarkRunner.Run<GetRequestBenchmarks>(new InProcessBenchmarkConfig());
