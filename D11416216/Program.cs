// C# 12.0, .NET 8 變數與資料型別學習範例
using System;
using System.Collections.Generic;

namespace VariableTypeDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. int 整數型別
            int a = 10;
            Console.WriteLine($"int: {a}");

            // 2. double 浮點數型別
            double b = 3.14159;
            Console.WriteLine($"double: {b}");

            // 3. float 浮點數型別
            float c = 2.718f;
            Console.WriteLine($"float: {c}");

            // 4. char 字元型別
            char d = 'A';
            Console.WriteLine($"char: {d}");

            // 5. string 字串型別
            string e = "Hello";
            Console.WriteLine($"string: {e}");

            // 6. bool 布林型別
            bool f = true;
            Console.WriteLine($"bool: {f}");

            // 7. decimal 高精度浮點數
            decimal g = 123.456m;
            Console.WriteLine($"decimal: {g}");

            // 8. byte 8位元無號整數
            byte h = 255;
            Console.WriteLine($"byte: {h}");

            // 9. short 16位元有號整數
            short i = -32768;
            Console.WriteLine($"short: {i}");

            // 10. long 64位元有號整數
            long j = 123456789012345;
            Console.WriteLine($"long: {j}");

            // 11. uint 32位元無號整數
            uint k = 4294967295;
            Console.WriteLine($"uint: {k}");

            // 12. ulong 64位元無號整數
            ulong l = 18446744073709551615;
            Console.WriteLine($"ulong: {l}");

            // 13. ushort 16位元無號整數
            ushort m = 65535;
            Console.WriteLine($"ushort: {m}");

            // 14. sbyte 8位元有號整數
            sbyte n = -128;
            Console.WriteLine($"sbyte: {n}");

            // 15. object 物件型別
            object o = "物件型別";
            Console.WriteLine($"object: {o}");

            // 16. dynamic 動態型別
            dynamic p = 123;
            Console.WriteLine($"dynamic: {p}");
            p = "動態型別";
            Console.WriteLine($"dynamic: {p}");

            // 17. 常數 const
            const double PI = 3.14159;
            Console.WriteLine($"const: {PI}");

            // 18. readonly 只讀欄位
            ReadonlyDemo demo = new ReadonlyDemo(99);
            Console.WriteLine($"readonly: {demo.Value}");

            // 19. var 型別推斷
            var q = "自動型別推斷";
            Console.WriteLine($"var: {q}");

            // 20. Nullable 型別
            int? r = null;
            Console.WriteLine($"Nullable int: {r}");
            r = 100;
            Console.WriteLine($"Nullable int: {r}");

            // 21. enum 列舉型別
            Weekday day = Weekday.Friday;
            Console.WriteLine($"enum: {day}");

            // 22. struct 結構型別
            Point pt = new Point(3, 4);
            Console.WriteLine($"struct: ({pt.X}, {pt.Y})");

            // 23. 類別 class
            Student stu = new Student("小明", 20);
            Console.WriteLine($"class: {stu.Name}, {stu.Age}");

            // 24. 陣列 array
            int[] arr = { 1, 2, 3 };
            Console.WriteLine($"array: {string.Join(",", arr)}");

            // 25. List 泛型集合
            List<string> list = new List<string> { "A", "B", "C" };
            Console.WriteLine($"List: {string.Join(",", list)}");

            // 26. Dictionary 字典
            Dictionary<string, int> dict = new Dictionary<string, int> { { "apple", 5 }, { "banana", 3 } };
            Console.WriteLine($"Dictionary: apple={dict["apple"]}");

            // 27. 型別轉換 (隱式)
            double s = a; // int -> double
            Console.WriteLine($"隱式型別轉換: {s}");

            // 28. 型別轉換 (顯式)
            int t = (int)b; // double -> int
            Console.WriteLine($"顯式型別轉換: {t}");

            // 29. Parse 轉型
            string strNum = "123";
            int u = int.Parse(strNum);
            Console.WriteLine($"Parse: {u}");

            // 30. TryParse 安全轉型
            bool ok = int.TryParse("456", out int v);
            Console.WriteLine($"TryParse: {ok}, {v}");

            // 31. Convert 類型轉換
            double w = Convert.ToDouble("3.14");
            Console.WriteLine($"Convert: {w}");

            // 32. 字串插值
            string info = $"姓名:{stu.Name}, 年齡:{stu.Age}";
            Console.WriteLine($"字串插值: {info}");

            // 33. 字串長度
            Console.WriteLine($"字串長度: {e.Length}");

            // 34. 字串分割
            string[] words = "A,B,C".Split(',');
            Console.WriteLine($"字串分割: {string.Join("|", words)}");

            // 35. 字串合併
            string combined = string.Concat("Hello", " ", "World");
            Console.WriteLine($"字串合併: {combined}");

            // 36. 字串轉大寫
            Console.WriteLine($"大寫: {e.ToUpper()}");

            // 37. 字串轉小寫
            Console.WriteLine($"小寫: {e.ToLower()}");

            // 38. 算術運算子
            int sum = a + u;
            Console.WriteLine($"加法: {sum}");

            // 39. 比較運算子
            bool cmp = a > u;
            Console.WriteLine($"比較: {cmp}");

            // 40. 邏輯運算子
            bool logic = f && cmp;
            Console.WriteLine($"邏輯: {logic}");

            // 41. 位元運算子
            int bit = a | u;
            Console.WriteLine($"位元運算: {bit}");

            // 42. 遞增運算子
            a++;
            Console.WriteLine($"遞增: {a}");

            // 43. 遞減運算子
            a--;
            Console.WriteLine($"遞減: {a}");

            // 44. 複合運算子
            a += 5;
            Console.WriteLine($"複合運算: {a}");

            // 45. 條件運算子
            string result = (a > 10) ? "大於10" : "小於等於10";
            Console.WriteLine($"條件運算: {result}");

            // 46. null 合併運算子
            string nullStr = null;
            string showStr = nullStr ?? "預設值";
            Console.WriteLine($"null合併: {showStr}");

            // 47. is 型別判斷
            Console.WriteLine($"is判斷: {o is string}");

            // 48. as 型別轉換
            string asStr = o as string;
            Console.WriteLine($"as轉換: {asStr}");

            // 49. foreach 迴圈
            foreach (var item in list)
            {
                Console.WriteLine($"foreach: {item}");
            }

            // 50. for 迴圈
            for (int idx = 0; idx < arr.Length; idx++)
            {
                Console.WriteLine($"for: {arr[idx]}");
            }

            // 51. while 迴圈
            int cnt = 0;
            while (cnt < 3)
            {
                Console.WriteLine($"while: {cnt}");
                cnt++;
            }

            // 52. do-while 迴圈
            cnt = 0;
            do
            {
                Console.WriteLine($"do-while: {cnt}");
                cnt++;
            } while (cnt < 2);

            // 53. switch 陳述式
            switch (day)
            {
                case Weekday.Monday:
                    Console.WriteLine("星期一");
                    break;
                case Weekday.Friday:
                    Console.WriteLine("星期五");
                    break;
                default:
                    Console.WriteLine("其他");
                    break;
            }

            // 54. 局部變數
            int localVar = 123;
            Console.WriteLine($"局部變數: {localVar}");

            // 55. 全域變數 (類別欄位)
            Console.WriteLine($"全域變數: {GlobalDemo.GlobalValue}");

            // 56. 方法呼叫
            int addResult = Add(5, 7);
            Console.WriteLine($"方法呼叫: {addResult}");

            // 57. 屬性
            stu.Age = 21;
            Console.WriteLine($"屬性: {stu.Age}");

            // 58. 例外處理
            try
            {
                int err = int.Parse("abc");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"例外: {ex.Message}");
            }

            // 59. 參數預設值
            Console.WriteLine($"預設參數: {DefaultParam(5)}");
            Console.WriteLine($"預設參數: {DefaultParam(5, 10)}");

            // 60. 局部函式
            int LocalAdd(int x, int y) => x + y;
            Console.WriteLine($"局部函式: {LocalAdd(2, 3)}");
        }

        // 方法範例
        static int Add(int x, int y) => x + y;
        static int DefaultParam(int x, int y = 1) => x + y;
    }

    // readonly 範例
    class ReadonlyDemo
    {
        public readonly int Value;
        public ReadonlyDemo(int v) { Value = v; }
    }

    // enum 範例
    enum Weekday { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }

    // struct 範例
    struct Point
    {
        public int X, Y;
        public Point(int x, int y) { X = x; Y = y; }
    }

    // class 範例
    class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Student(string name, int age) { Name = name; Age = age; }
    }

    // 全域變數範例
    public static class GlobalDemo
    {
        public static int GlobalValue = 888;
    }
}
