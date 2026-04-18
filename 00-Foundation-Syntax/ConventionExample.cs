using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// C# 10+ File-scoped namespace: 들여쓰기를 줄여 가독성을 높입니다.
namespace FoundationSyntax;

/// <summary>
/// ConventionExample.md의 내용을 바탕으로 작성된 컨벤션 예시 파일입니다.
/// </summary>
public interface IUserProcessor
{
    // 인터페이스는 'I'로 시작, 메서드는 PascalCase, 비동기는 'Async' 접미사
    Task<string> ProcessUserAsync(int id);
}

public class ConventionExample : IUserProcessor
{
    // 1. Private Field: '_camelCase' (언더바 필수)
    private readonly List<string> _userDatabase;
    private readonly string _prefix;

    // 4-①. 생성자 주입 (Constructor Injection)
    // 2. Allman Style: 중괄호는 다음 줄에
    public ConventionExample(List<string> initialData, string prefix = "PROCESSED")
    {
        _userDatabase = initialData;
        _prefix = prefix;
    }

    // 1. Property: PascalCase (외부 노출 속성)
    public int TotalUsers => _userDatabase.Count;

    public async Task<string> ProcessUserAsync(int userId)
    {
        // 1. Local Variable: camelCase
        // 2. var: 타입을 명확히 알 수 있을 때만 (new ...) 사용 권장
        var userIdString = userId.ToString();

        // 4-②, ③. LINQ와 예외 처리 (Modern C# Style)
        // Find or Throw: 없으면 즉시 예외를 던져 로직을 한 줄로 요약
        string user = _userDatabase.FirstOrDefault(u => u.Contains(userIdString))
            ?? throw new InvalidOperationException($"ID가 {userId}인 사용자를 찾을 수 없습니다.");

        await Task.Delay(50); // 비동기 작업 시뮬레이션
        return $"{_prefix}: {user}";
    }
}

// 1. Enum: PascalCase (타입명과 멤버 모두)
public enum UserRole
{
    Admin,
    StandardUser,
    Guest
}
