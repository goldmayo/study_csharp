using System;

namespace FoundationSyntax;

class TypeCheck
{
    static void Main()
    {
        string s = "Hello";
        int i = 123;

        // 1. Is it a Class? (IsClass 속성 확인)
        Console.WriteLine($"string은 클래스인가? {typeof(string).IsClass}"); // True
        Console.WriteLine($"int는 클래스인가? {typeof(int).IsClass}");       // False (Value Type)

        // 2. Reference Equality vs Value Equality
        string s1 = "Hello";
        string s2 = new string("Hello".ToCharArray()); // 새로운 객체 생성

        Console.WriteLine($"내용 비교 (s1 == s2): {s1 == s2}"); // True (내용이 같으니까)
        
        // Object.ReferenceEquals는 "주소"가 같은지 확인합니다.
        // string은 내부적으로 문자열 풀링(String Pooling)을 하지만, 
        // 강제로 새 객체를 만들면 주소가 다를 수 있습니다.
        Console.WriteLine($"주소 비교: {Object.ReferenceEquals(s1, s2)}"); 
    }
}
