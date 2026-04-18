using System;

namespace FoundationSyntax
{
    // Struct: Value Type (값 타입) - Stack에 할당됨
    public struct PointStruct
    {
        public int X;
        public int Y;
    }

    // Class: Reference Type (참조 타입) - Heap에 할당됨
    public class PointClass
    {
        public int X;
        public int Y;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Struct (Value Type) Experiment ===");
            PointStruct s1 = new PointStruct { X = 10, Y = 10 };
            PointStruct s2 = s1; // 값이 '복사'됨 (독립적인 인스턴스)
            s2.X = 99;

            Console.WriteLine($"s1.X: {s1.X}"); // 출력: 10 (s2의 변경이 s1에 영향을 주지 않음)
            Console.WriteLine($"s2.X: {s2.X}"); // 출력: 99


            Console.WriteLine("\n=== Class (Reference Type) Experiment ===");
            PointClass c1 = new PointClass { X = 10, Y = 10 };
            PointClass c2 = c1; // '참조(주소)'가 복사됨 (동일한 객체를 가리킴)
            c2.X = 99;

            Console.WriteLine($"c1.X: {c1.X}"); // 출력: 99 (c2를 바꿨는데 c1도 바뀜!)
            Console.WriteLine($"c2.X: {c2.X}"); // 출력: 99
            
            Console.WriteLine("\n=== Call by Reference (ref) Experiment ===");
            int a = 10;
            ModifyValue(a);
            Console.WriteLine($"After ModifyValue(a): {a}"); // 여전히 10 (값 복사)

            ModifyReference(ref a);
            Console.WriteLine($"After ModifyReference(ref a): {a}"); // 99로 바뀜 (주소 전달)
            
            Console.WriteLine("\n[Key Takeaway]");
            Console.WriteLine("1. Struct: 대입 시 전체 데이터가 복사되어 독립적입니다. (Stack)");
            Console.WriteLine("2. Class: 대입 시 메모리 주소만 복사되어 같은 객체를 공유합니다. (Heap)");
            Console.WriteLine("3. ref: 값 타입이라도 강제로 주소를 넘겨 원본을 수정할 수 있습니다.");
        }

        static void ModifyValue(int val)
        {
            val = 99;
        }

        static void ModifyReference(ref int val)
        {
            val = 99;
        }
    }
}
