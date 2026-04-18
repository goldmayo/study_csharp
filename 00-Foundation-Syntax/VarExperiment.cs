using System;
using System.Collections.Generic;

namespace FoundationSyntax;

class VarExperiment
{
    static void Main()
    {
        // 1. 명확한 타입 추론
        var count = 10;           // int로 결정
        var name = "Gemini";     // string으로 결정
        var list = new List<int>(); // List<int>로 결정

        // 2. 타입 변경 시도 (에러 발생 구역)
        // count = "10"; // 🔴 컴파일 에러: 'string'을 'int'에 할당할 수 없음
        
        // 3. var의 한계: 선언과 동시에 초기화해야 함
        // var x; // 🔴 컴파일 에러: 초기화되지 않은 var는 타입을 알 수 없음
        
        // 4. 실무에서 var가 빛을 발하는 순간 (복잡한 타입)
        // Explicit: Dictionary<string, List<int>> data = new Dictionary<string, List<int>>();
        var data = new Dictionary<string, List<int>>(); // 훨씬 간결함
        
        // 5. 컴파일러가 추론한 실제 타입 확인 (런타임)
        Console.WriteLine($"count type: {count.GetType()}");
        Console.WriteLine($"data type: {data.GetType()}");
    }
}
