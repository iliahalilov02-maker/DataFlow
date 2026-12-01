using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;

class Program
{
   
    static BigInteger FibNaive(int n)
    {
        if (n <= 1) return n;
        return FibNaive(n - 1) + FibNaive(n - 2);
    }

    static BigInteger FibMemo(int n, Dictionary<int, BigInteger>? memo = null)
    {
        memo ??= new Dictionary<int, BigInteger>();
        if (n <= 1) return n;
        if (memo.TryGetValue(n, out var cached)) return cached;
        var result = FibMemo(n - 1, memo) + FibMemo(n - 2, memo);
        memo[n] = result;
        return result;
    }

    // ============================================================
    // 3. Табуляция (bottom-up ДП) — O(n) время, O(n) память
    // ============================================================
    static BigInteger FibTab(int n)
    {
        if (n <= 1) return n;
        var dp = new BigInteger[n + 1];
        dp[1] = 1;
        for (int i = 2; i <= n; i++)
            dp[i] = dp[i - 1] + dp[i - 2];
        return dp[n];
    }

    static BigInteger FibOpt(int n)
    {
        BigInteger a = 0, b = 1;
        for (int i = 0; i < n; i++)
            (a, b) = (b, a + b);
        return a;
    }
static BigInteger FibMatrix(int n)
    {
        if (n == 0) return 0;

        static (BigInteger a, BigInteger b, BigInteger c, BigInteger d) Mul(
            (BigInteger a, BigInteger b, BigInteger c, BigInteger d) x,
            (BigInteger a, BigInteger b, BigInteger c, BigInteger d) y)
            => (x.a * y.a + x.b * y.c,
                x.a * y.b + x.b * y.d,
                x.c * y.a + x.d * y.c,
                x.c * y.b + x.d * y.d);

        var result = (a: BigInteger.One, b: BigInteger.Zero,
                      c: BigInteger.Zero, d: BigInteger.One); // единичная
        var m = (a: BigInteger.One, b: BigInteger.One,
                 c: BigInteger.One, d: BigInteger.Zero);       // [[1,1],[1,0]]

        int p = n;
        while (p > 0)
        {
            if ((p & 1) == 1) result = Mul(result, m);
            m = Mul(m, m);
            p >>= 1;
        }
        return result.b; // элемент [0][1] = F(n)
    }

    static BigInteger FibFastDoubling(int n)
    {
        static (BigInteger fk, BigInteger fk1) Fib(int k)
        {
            if (k == 0) return (0, 1);
            var (a, b) = Fib(k >> 1);
            var c = a * (2 * b - a);   // F(2k)   = F(k)*(2F(k+1) - F(k))
            var d = a * a + b * b;     // F(2k+1) = F(k)^2 + F(k+1)^2
            return (k & 1) == 1 ? (d, c + d) : (c, d);
        }
        return Fib(n).fk;
    }

    static void Main()
    {
        var impls = new (string Name, Func<int, BigInteger> F)[]
        {
            ("naive",         FibNaive),
            ("memo",          n => FibMemo(n)),
            ("tab",           FibTab),
            ("opt",           FibOpt),
            ("matrix",        FibMatrix),
            ("fast_doubling", FibFastDoubling),
        };

        BigInteger[] expected = { 0, 1, 1, 2, 3, 5, 8, 13, 21, 34, 55 };
        Console.WriteLine("Проверка корректности:");
        foreach (var (name, f) in impls)
        {
            bool ok = true;
            for (int i = 0; i < expected.Length; i++)
            {
                if (f(i) != expected[i]) { ok = false; break; }
            }
            Console.WriteLine($"  {name,-14} {(ok ? "OK" : "ОШИБКА")}");
        }
        Console.WriteLine();

        var tests = new (string Name, Func<int, BigInteger> F, int N)[]
        {
            ("naive",         FibNaive,          30),
            ("memo",          n => FibMemo(n),   5000),
            ("tab",           FibTab,            5000),
            ("opt",           FibOpt,            5000),
            ("matrix",        FibMatrix,         100_000),
            ("fast_doubling", FibFastDoubling,   100_000),
        };

        Console.WriteLine("Бенчмарки:");
        Console.WriteLine($"{"метод",-14} {"n",7} {"время, мс",14} {"цифр",8}");
        Console.WriteLine(new string('-', 46));

        foreach (var (name, f, n) in tests)
        {
            var sw = Stopwatch.StartNew();
            var r = f(n);
            sw.Stop();
            Console.WriteLine($"{name,-14} {n,7} {sw.Elapsed.TotalMilliseconds,14:F3} {r.ToString().Length,8}");
        }
    }
}