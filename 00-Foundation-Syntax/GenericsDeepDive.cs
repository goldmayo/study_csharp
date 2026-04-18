using System;
using System.Collections.Generic;

namespace FoundationSyntax;

public class GenericBox<T>
{
    // required: 객체 생성 시 반드시 초기화해야 함을 강제 (C# 11)
    public required T Content { get; set; }
    
    public void PrintType() => Console.WriteLine($"내용물의 실제 타입: {typeof(T)}");
}

class GenericsDeepDive
{
    static void Main()
    {
        // required 속성이므로 반드시 초기화 리스트 { } 를 사용해야 함
        var intBox = new GenericBox<int> { Content = 123 };
        var strBox = new GenericBox<string> { Content = "Hello" };

        // 1. 런타임 타입 확인 (Reified Types)
        // TS에서는 컴파일 후 타입이 사라지지만, C#은 끝까지 기억함
        intBox.PrintType(); // System.Int32
        strBox.PrintType(); // System.String

        // 2. 타입 세이프티 (강력한 정적 타이핑)
        // intBox.Content = "Wrong Type"; // 🔴 컴파일 에러

        // 3. 제네릭 제약 조건 (Constraints)
        // TS의 'extends'와 유사하지만 훨씬 강력함
        PrintIfClass(strBox);
        // PrintIfClass(intBox); // 🔴 컴파일 에러: int는 class가 아님
    }

    // where T : class -> T는 반드시 참조 타입이어야 한다는 제약
    static void PrintIfClass<T>(T item) where T : class
    {
        Console.WriteLine($"참조 타입 데이터: {item}");
    }
}
