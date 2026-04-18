using System;

// 1. File-scoped namespace (C# 10): 중괄호 없이 파일 전체에 네임스페이스 적용
namespace FoundationSyntax;

// 2. Primary Constructor (C# 12): 클래스 이름 옆에 매개변수를 바로 선언
// 이 문법 하나로 생성자, 필드 할당이 끝납니다.
public class User(int id, string name)
{
    // 3. Properties (get; set; init;)
    // get; set; -> 읽기/쓰기 가능 (JS의 일반 객체 속성)
    // get; init; -> 객체 생성 시점에 딱 한 번만 설정 가능 (Immutability 확보)
    public int Id { get; init; } = id;
    public string Name { get; set; } = name;

    // 4. Expression-bodied member (C# 6+): 화살표 함수와 유사한 간결한 표현
    public void PrintInfo() => Console.WriteLine($"ID: {Id}, Name: {Name}");
}

class Program
{
    static void Main()
    {
        // 5. 'var'의 사용: 컴파일러가 User 타입임을 추론함 (강력한 정적 타이핑)
        var user1 = new User(1, "Alice");
        
        user1.Name = "Bob"; // set 가능
        // user1.Id = 2;    // 에러! init 속성은 변경 불가 (ReadOnly와 유사)

        user1.PrintInfo();

        // 6. Target-typed new (C# 9): 좌항에 타입이 명시되어 있으면 new 뒤의 타입을 생략 가능
        User user2 = new(2, "Charlie");
        user2.PrintInfo();
        
        // 7. 강력한 타입 시스템: TS와 달리 런타임에도 타입 정보가 완벽히 유지됨
        Console.WriteLine($"Type of user1: {user1.GetType().Name}");
    }
}
