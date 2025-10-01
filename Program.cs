using System;
using System.Collections.Generic;

// 列舉型別
enum WeekDay { Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, Saturday }

// 結構型別
struct Point
{
    public int X;
    public int Y;
}

class Program
{
    static void Main(string[] args)
    {
        // 整數型別
        byte a1 = 1;
        sbyte a2 = -1;
        short a3 = 2;
        ushort a4 = 3;
        int a5 = 4;
        uint a6 = 5;
        long a7 = 6L;
        ulong a8 = 7UL;
        byte a9 = 8;
        short a10 = 9;
        int a11 = 10;
        long a12 = 11L;
        ushort a13 = 12;
        uint a14 = 13;
        ulong a15 = 14UL;
        sbyte a16 = -2;
        int a17 = 15;
        long a18 = 16L;
        short a19 = 17;
        byte a20 = 18;

        // 浮點數型別
        float b1 = 1.23F;
        double b2 = 4.56;
        decimal b3 = 7.89M;
        float b4 = 2.34F;
        double b5 = 5.67;
        decimal b6 = 8.90M;
        float b7 = 3.45F;
        double b8 = 6.78;
        decimal b9 = 9.01M;
        float b10 = 4.56F;

        // 字元型別
        char c1 = 'A';
        char c2 = '中';
        char c3 = '\n';
        char c4 = 'B';
        char c5 = 'C';

        // 字串型別
        string d1 = "Hello";
        string d2 = "World";
        string d3 = @"多行\n字串";
        string d4 = null;
        string d5 = "C#";
        string d6 = "資料型別";
        string d7 = "變數";
        string d8 = "學習";
        string d9 = ".NET";
        string d10 = "2024";

        // 布林型別
        bool e1 = true;
        bool e2 = false;
        bool e3 = 5 > 3;
        bool e4 = 2 < 1;
        bool e5 = !e2;

        // 陣列型別
        int[] f1 = { 1, 2, 3 };
        string[] f2 = { "A", "B", "C" };
        double[] f3 = new double[5];
        bool[] f4 = { true, false, true };
        char[] f5 = { 'X', 'Y', 'Z' };
        int[] f6 = new int[10];
        string[] f7 = new string[4] { "甲", "乙", "丙", "丁" };

        // 物件型別
        object g1 = 123;
        object g2 = "物件";
        object g3 = new Point { X = 10, Y = 20 };
        object g4 = b2;
        object g5 = d1;

        // 列舉型別
        WeekDay h1 = WeekDay.Monday;
        WeekDay h2 = WeekDay.Friday;
        WeekDay h3 = WeekDay.Sunday;
        WeekDay h4 = WeekDay.Wednesday;
        WeekDay h5 = WeekDay.Thursday;

        // 結構型別
        Point i1 = new Point { X = 1, Y = 2 };
        Point i2 = new Point { X = 3, Y = 4 };
        Point i3 = new Point { X = 5, Y = 6 };
        Point i4 = new Point { X = 7, Y = 8 };
        Point i5 = new Point { X = 9, Y = 10 };

        // Nullable 型別
        int? j1 = null;
        double? j2 = 3.14;
        bool? j3 = true;
        int? j4 = 100;
        bool? j5 = null;

        // 集合型別
        List<int> k1 = new List<int> { 1, 2, 3 };
        Dictionary<string, int> k2 = new Dictionary<string, int> { { "A", 1 }, { "B", 2 } };
        HashSet<string> k3 = new HashSet<string> { "X", "Y", "Z" };
        List<string> k4 = new List<string> { "甲", "乙", "丙" };
        Dictionary<int, string> k5 = new Dictionary<int, string> { { 1, "一" }, { 2, "二" } };

        // 其他型別
        DateTime l1 = DateTime.Now;
        TimeSpan l2 = TimeSpan.FromMinutes(5);
        Guid l3 = Guid.NewGuid();
        DateTime l4 = new DateTime(2024, 1, 1);
        TimeSpan l5 = TimeSpan.FromSeconds(30);

        // 顯示部分變數
        Console.WriteLine($"a1: {a1}, a5: {a5}, b1: {b1}, d1: {d1}, e1: {e1}");
        Console.WriteLine($"f1[0]: {f1[0]}, g2: {g2}, h1: {h1}, i1.X: {i1.X}");
        Console.WriteLine($"j2: {j2}, k2['A']: {k2["A"]}, l1: {l1}");
        Console.WriteLine($"c2: {c2}, d6: {d6}, e3: {e3}, f2[1]: {f2[1]}");
        Console.WriteLine($"i5.X: {i5.X}, j4: {j4}, k4[2]: {k4[2]}, l4: {l4}");
    }
}
