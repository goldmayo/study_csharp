using System;

namespace FoundationSyntax;

class EssentialKeywords
{
    static void Main()
    {
        // 1. params: 가변 인자 (JS의 ...args)
        PrintSum("합계", 1, 2, 3, 4, 5);

        // 2. out: 여러 값 반환하기
        GetUserInfo(out string name, out int age);
        Console.WriteLine($"Out 결과 -> Name: {name}, Age: {age}");

        // 3. 문자열 3종 세트
        string path = @"C:\Users\Documents"; // Verbatim
        string json = """
        {
            "name": "Gemini",
            "version": 2.0
        }
        """; // Raw String Literal (C# 11)
        Console.WriteLine($"Path: {path}\nJSON: {json}");

        // 4. Nullable Value Types
        int? nullableInt = null;
        // ?? 연산자: null이면 0을 사용 (JS의 ??와 동일)
        Console.WriteLine($"Nullable: {nullableInt ?? 0}");

        // 5. 익명 타입 (JS 객체 리터럴과 유사)
        var person = new { Name = "Bob", Job = "Developer" };
        Console.WriteLine($"Anonymous: {person.Name} is a {person.Job}");
    }

    static void PrintSum(string label, params int[] numbers)
    {
        int sum = 0;
        foreach (var n in numbers) sum += n;
        Console.WriteLine($"{label}: {sum}");
    }

    static void GetUserInfo(out string name, out int age)
    {
        name = "Alice"; // out 변수는 반드시 함수 안에서 값을 할당해야 함
        age = 30;
    }
}
