using System.Reflection;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;

/*
// * Summary *

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26100.4349/24H2/2024Update/HudsonValley)
Intel Core Ultra 9 285H 2.90GHz, 1 CPU, 16 logical and 16 physical coresx
.NET SDK 10.0.103
  [Host]    : .NET 10.0.3 (10.0.3, 10.0.326.7603), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.3 (10.0.3, 10.0.326.7603), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0

| Method                           | Mean       | Error     | StdDev    | Median     | Ratio     | RatioSD | Rank | Gen0   | Allocated | Alloc Ratio |
|--------------------------------- |-----------:|----------:|----------:|-----------:|----------:|--------:|-----:|-------:|----------:|------------:|
| DirectCall                       |  0.0163 ns | 0.0059 ns | 0.0055 ns |  0.0165 ns |     1.114 |    0.53 |    3 |      - |         - |          NA |
| ReflectionNewInstance            | 13.3094 ns | 0.0532 ns | 0.0472 ns | 13.3004 ns |   907.548 |  296.26 |   13 | 0.0019 |      24 B |          NA |
| ReflectionConstructorNewInstance |  4.2765 ns | 0.0948 ns | 0.0887 ns |  4.2851 ns |   291.611 |   95.37 |    8 | 0.0019 |      24 B |          NA |
| ActivatorCreateInstance          |  3.7428 ns | 0.1026 ns | 0.1098 ns |  3.7896 ns |   255.216 |   83.62 |    7 | 0.0019 |      24 B |          NA |
| GetMethod                        |  7.4343 ns | 0.0216 ns | 0.0192 ns |  7.4364 ns |   506.932 |  165.48 |   11 |      - |         - |          NA |
| MethodInvoke                     | 17.7919 ns | 0.3646 ns | 0.3901 ns | 17.8309 ns | 1,213.204 |  396.74 |   14 | 0.0089 |     112 B |          NA |
| GetField                         |  3.1002 ns | 0.0406 ns | 0.0380 ns |  3.1118 ns |   211.400 |   69.05 |    6 |      - |         - |          NA |
| ReflectionFieldGet               |  4.5994 ns | 0.1052 ns | 0.0984 ns |  4.5858 ns |   313.623 |  102.59 |    9 | 0.0019 |      24 B |          NA |
| ReflectionFieldSet               |  5.4594 ns | 0.1240 ns | 0.1100 ns |  5.4757 ns |   372.271 |  121.76 |   10 | 0.0019 |      24 B |          NA |
| ReflectionMethodGetValue         |  5.2091 ns | 0.1340 ns | 0.1254 ns |  5.2045 ns |   355.203 |  116.25 |   10 | 0.0019 |      24 B |          NA |
| ReflectionMethodSetValue         | 10.4939 ns | 0.2174 ns | 0.2503 ns | 10.4793 ns |   715.563 |  234.07 |   12 | 0.0045 |      56 B |          NA |
| DelegateInvoke                   |  0.5923 ns | 0.0044 ns | 0.0037 ns |  0.5905 ns |    40.389 |   13.19 |    4 |      - |         - |          NA |
| DelegateGetValue                 |  3.5313 ns | 0.1020 ns | 0.1133 ns |  3.5503 ns |   240.795 |   78.95 |    7 | 0.0019 |      24 B |          NA |
| DelegateSetValue                 |  0.5950 ns | 0.0018 ns | 0.0014 ns |  0.5954 ns |    40.575 |   13.25 |    4 |      - |         - |          NA |
| LambdaGetValue                   |  0.0003 ns | 0.0012 ns | 0.0011 ns |  0.0000 ns |     0.020 |    0.08 |    1 |      - |         - |          NA |
| LambdaSetValue                   |  0.0000 ns | 0.0002 ns | 0.0002 ns |  0.0000 ns |     0.003 |    0.01 |    1 |      - |         - |          NA |
| StaticLambdaGetValue             |  0.0062 ns | 0.0077 ns | 0.0072 ns |  0.0048 ns |     0.420 |    0.52 |    2 |      - |         - |          NA |
| StaticLambdaSetValue             |  0.0000 ns | 0.0000 ns | 0.0000 ns |  0.0000 ns |     0.000 |    0.00 |    1 |      - |         - |          NA |
| DynamicInvoke                    |  5.5124 ns | 0.1207 ns | 0.1569 ns |  5.5209 ns |   375.885 |  123.07 |   10 | 0.0019 |      24 B |          NA |
| DynamicGetValue                  |  5.2326 ns | 0.1199 ns | 0.1231 ns |  5.2186 ns |   356.806 |  116.74 |   10 | 0.0019 |      24 B |          NA |
| DynamicSetValue                  |  2.0385 ns | 0.0426 ns | 0.0398 ns |  2.0436 ns |   139.002 |   45.45 |    5 |      - |         - |          NA |
| ExpressionInvoke                 |  0.5921 ns | 0.0057 ns | 0.0048 ns |  0.5916 ns |    40.372 |   13.19 |    4 |      - |         - |          NA |

// * Warnings *
ZeroMeasurement
  ReflectionBenchmark.DirectCall: .NET 10.0           -> The method duration is indistinguishable from the empty method duration
  ReflectionBenchmark.LambdaGetValue: .NET 10.0       -> The method duration is indistinguishable from the empty method duration
  ReflectionBenchmark.LambdaSetValue: .NET 10.0       -> The method duration is indistinguishable from the empty method duration
  ReflectionBenchmark.StaticLambdaGetValue: .NET 10.0 -> The method duration is indistinguishable from the empty method duration
  ReflectionBenchmark.StaticLambdaSetValue: .NET 10.0 -> The method duration is indistinguishable from the empty method duration

// * Hints *
Outliers
  ReflectionBenchmark.ReflectionNewInstance: .NET 10.0    -> 1 outlier  was  removed (15.35 ns)
  ReflectionBenchmark.ActivatorCreateInstance: .NET 10.0  -> 1 outlier  was  detected (5.01 ns)
  ReflectionBenchmark.GetMethod: .NET 10.0                -> 1 outlier  was  removed (9.19 ns)
  ReflectionBenchmark.MethodInvoke: .NET 10.0             -> 1 outlier  was  detected (18.29 ns)
  ReflectionBenchmark.ReflectionFieldSet: .NET 10.0       -> 1 outlier  was  removed, 2 outliers were detected (5.95 ns, 6.46 ns)
  ReflectionBenchmark.ReflectionMethodSetValue: .NET 10.0 -> 1 outlier  was  detected (10.50 ns)
  ReflectionBenchmark.DelegateInvoke: .NET 10.0           -> 2 outliers were removed (1.44 ns, 1.44 ns)
  ReflectionBenchmark.DelegateGetValue: .NET 10.0         -> 1 outlier  was  detected (4.81 ns)
  ReflectionBenchmark.DelegateSetValue: .NET 10.0         -> 3 outliers were removed, 5 outliers were detected (1.42 ns, 1.42 ns, 1.43 ns..1.45 ns)
  ReflectionBenchmark.StaticLambdaSetValue: .NET 10.0     -> 3 outliers were removed (0.83 ns..0.83 ns)
  ReflectionBenchmark.DynamicInvoke: .NET 10.0            -> 1 outlier  was  removed (6.79 ns)
  ReflectionBenchmark.DynamicGetValue: .NET 10.0          -> 1 outlier  was  detected (5.68 ns)
  ReflectionBenchmark.ExpressionInvoke: .NET 10.0         -> 2 outliers were removed (1.45 ns, 1.45 ns)

// * Legends *
  Mean        : Arithmetic mean of all measurements
  Error       : Half of 99.9% confidence interval
  StdDev      : Standard deviation of all measurements
  Median      : Value separating the higher half of all measurements (50th percentile)
  Ratio       : Mean of the ratio distribution ([Current]/[Baseline])
  RatioSD     : Standard deviation of the ratio distribution ([Current]/[Baseline])
  Rank        : Relative position of current benchmark mean among all benchmarks (Arabic style)
  Gen0        : GC Generation 0 collects per 1000 operations
  Allocated   : Allocated memory per single operation (managed only, inclusive, 1KB = 1024B)
  Alloc Ratio : Allocated memory ratio distribution ([Current]/[Baseline])
  1 ns        : 1 Nanosecond (0.000000001 sec)

// * Diagnostic Output - MemoryDiagnoser *


// ***** BenchmarkRunner: End *****
 */
namespace CSharpBenchmark;

[SimpleJob(RuntimeMoniker.Net10_0)]
[Config(typeof(Config))]
[MemoryDiagnoser]
[RankColumn]
[BenchmarkCategory("Reflection")]
public class ReflectionBenchmark
{
    private class TestClass
    {
        private int _value = 42;

        public TestClass()
        {
        }

        public int GetValue()
        {
            return _value;
        }

        public void SetValue(int value)
        {
            _value = value;
        }

        public int Add(int a, int b)
        {
            return a + b;
        }
    }

    private TestClass _instance = new TestClass();
    private MethodInfo _getValueMethod = null!;
    private MethodInfo _setValueMethod = null!;
    private MethodInfo _addMethod = null!;
    private FieldInfo _valueField = null!;
    private ConstructorInfo _constructor = null!;
    private Func<TestClass, int, int, int> _addDelegate = null!;
    private Func<TestClass, int> _getValueDelegate = null!;
    private Action<TestClass, int> _setValueDelegate = null!;

    private Func<int> _lambdaGetValue = null!;
    private Action<int> _lambdaSetValue = null!;
    private Func<TestClass, int> _staticLambdaGetValue = null!;
    private Action<TestClass, int> _staticLambdaSetValue = null!;

    [GlobalSetup]
    public void Setup()
    {
        _getValueMethod = typeof(TestClass).GetMethod("GetValue", BindingFlags.Public | BindingFlags.Instance)!;
        _setValueMethod = typeof(TestClass).GetMethod("SetValue", BindingFlags.Public | BindingFlags.Instance)!;
        _addMethod = typeof(TestClass).GetMethod("Add", BindingFlags.Public | BindingFlags.Instance)!;
        _valueField = typeof(TestClass).GetField("_value", BindingFlags.NonPublic | BindingFlags.Instance)!;
        _constructor =
            typeof(TestClass).GetConstructor(BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null)!;

        // Create delegates for MethodInvoke benchmarks
        _addDelegate =
            (Func<TestClass, int, int, int>)Delegate.CreateDelegate(typeof(Func<TestClass, int, int, int>), _addMethod);
        _getValueDelegate =
            (Func<TestClass, int>)Delegate.CreateDelegate(typeof(Func<TestClass, int>), _getValueMethod);
        _setValueDelegate =
            (Action<TestClass, int>)Delegate.CreateDelegate(typeof(Action<TestClass, int>), _setValueMethod);

        // Lambda benchmarks
        _lambdaGetValue = _instance.GetValue;
        _lambdaSetValue = _instance.SetValue;
        _staticLambdaGetValue = x => x.GetValue();
        _staticLambdaSetValue = (x, v) => x.SetValue(v);
    }

    // ==================== Baseline ====================

    [Benchmark(Baseline = true)]
    public int DirectCall()
    {
        return _instance.Add(10, 20);
    }

    // ==================== Constructor Benchmarks ====================

    [Benchmark]
    public object ReflectionNewInstance()
    {
        return typeof(TestClass).GetConstructor(BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes,
            null)!.Invoke(null);
    }

    [Benchmark]
    public object ReflectionConstructorNewInstance()
    {
        return _constructor.Invoke(null);
    }

    [Benchmark]
    public object ActivatorCreateInstance()
    {
        return Activator.CreateInstance<TestClass>();
    }

    // ==================== Reflection Benchmarks ====================

    [Benchmark]
    public MethodInfo GetMethod()
    {
        return typeof(TestClass).GetMethod("Add", BindingFlags.Public | BindingFlags.Instance)!;
    }

    [Benchmark]
    public object MethodInvoke()
    {
        return _addMethod.Invoke(_instance, new object[] { 10, 20 });
    }

    [Benchmark]
    public FieldInfo GetField()
    {
        return typeof(TestClass).GetField("_value", BindingFlags.NonPublic | BindingFlags.Instance)!;
    }

    [Benchmark]
    public object ReflectionFieldGet()
    {
        return _valueField.GetValue(_instance);
    }

    [Benchmark]
    public void ReflectionFieldSet()
    {
        _valueField.SetValue(_instance, 100);
    }

    [Benchmark]
    public object ReflectionMethodGetValue()
    {
        return _getValueMethod.Invoke(_instance, null);
    }

    [Benchmark]
    public void ReflectionMethodSetValue()
    {
        _setValueMethod.Invoke(_instance, new object[] { 100 });
    }

    // ==================== Delegate Benchmarks (C# equivalent to MethodHandle) ====================

    [Benchmark]
    public int DelegateInvoke()
    {
        return _addDelegate(_instance, 10, 20);
    }

    [Benchmark]
    public object DelegateGetValue()
    {
        return _getValueDelegate(_instance);
    }

    [Benchmark]
    public void DelegateSetValue()
    {
        _setValueDelegate(_instance, 100);
    }

    // ==================== Lambda Benchmarks ====================

    [Benchmark]
    public int LambdaGetValue()
    {
        return _lambdaGetValue();
    }

    [Benchmark]
    public void LambdaSetValue()
    {
        _lambdaSetValue(100);
    }

    [Benchmark]
    public int StaticLambdaGetValue()
    {
        return _staticLambdaGetValue(_instance);
    }

    [Benchmark]
    public void StaticLambdaSetValue()
    {
        _staticLambdaSetValue(_instance, 100);
    }

    // ==================== Dynamic Invoke Benchmarks ====================

    [Benchmark]
    public int DynamicInvoke()
    {
        dynamic d = _instance;
        return d.Add(10, 20);
    }

    [Benchmark]
    public int DynamicGetValue()
    {
        dynamic d = _instance;
        return d.GetValue();
    }

    [Benchmark]
    public void DynamicSetValue()
    {
        dynamic d = _instance;
        d.SetValue(100);
    }

    // ==================== Expression Tree Benchmarks (advanced reflection alternative) ====================

    [Benchmark]
    public int ExpressionInvoke()
    {
        return _addDelegate(_instance, 10, 20);
    }

    private class Config : ManualConfig
    {
        public Config()
        {
            SummaryStyle = BenchmarkDotNet.Reports.SummaryStyle.Default.WithMaxParameterColumnWidth(50);
        }
    }
}