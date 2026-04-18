using System;

namespace FoundationSyntax;

class TypeMaster
{
    static void Main()
    {
        object[] items = { 123, "Hello", 45.6, null! };

        foreach (var item in items)
        {
            // 1. 'is' 패턴 매칭: 타입을 체크함과 동시에 변수(val)에 할당
            if (item is int val)
            {
                Console.WriteLine($"정수 발견: {val * 2}");
            }
            // 2. 'as' 연산자: 변환 실패 시 null 반환
            else if (item as string is string s)
            {
                Console.WriteLine($"문자열 발견: {s.ToUpper()}");
            }
            // 3. 실수형(double) 처리 추가
            else if (item is double d)
            {
                Console.WriteLine($"실수 발견: {d:F1}"); // 소수점 한 자리까지 출력
            }
            // 4. Null 체크
            else if (item is null)
            {
                Console.WriteLine("null입니다.");
            }
            // 5. 그 외 모든 타입 (Catch-all)
            else
            {
                Console.WriteLine($"알 수 없는 타입: {item.GetType().Name}");
            }
        }

        // 4. 현대 C#의 꽃: Switch Expression (식)
        object input = 42;
        string result = input switch
        {
            int i when i > 100 => "큰 숫자",
            int i              => "적당한 숫자",
            string s           => $"문자열: {s}",
            _                  => "알 수 없는 타입" // default case
        };

        Console.WriteLine($"Switch 결과: {result}");
    }
}
