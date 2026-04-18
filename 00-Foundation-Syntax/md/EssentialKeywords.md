# C# 실무 필수 키워드 (Essential Keywords)

이 노트는 JS/TS 개발자가 C#의 함수 설계와 데이터 처리를 마주할 때 반드시 알아야 하는 핵심 키워드들을 정리합니다.

---

## 1. 매개변수 한정자 (Parameter Modifiers)

함수에 인자를 넘기는 방식에 대한 '태도'를 결정합니다.

| 키워드 | 설명 | JS 대응 | 예시 코드 |
| :--- | :--- | :--- | :--- |
| **`params`** | 개수 제한 없는 가변 인자 전달 | `...args` | `void Log(params string[] msgs)` |
| **`out`** | 여러 개의 값을 반환할 때 사용 | (없음) | `bool TryParse(string s, out int result)` |
| **`ref`** | 값 타입 변수의 **원본 주소**를 전달 | (없음) | `void Swap(ref int a, ref int b)` |
| **`in`** | 주소만 전달하되 **수정 불가** (성능 최적화) | (없음) | `void Read(in LargeStruct data)` |

### 💡 `out` 예시

```csharp
void GetUser(out string name, out int age) {
    name = "Alice"; // 반드시 내부에서 할당해야 함
    age = 25;
}

GetUser(out var n, out var a); // 한 번에 두 값을 가져옴
```

---

## 2. 현대적 문자열 핸들링 (Modern String Literals)

C#은 문자열 처리가 매우 강력하고 직관적입니다.

- **`$` (Interpolation):** JS의 백틱(`` `${}` ``)과 동일. `$ "Name: {name}"`
- **`@` (Verbatim):** 이스케이프(`\`)를 무시하고 줄바꿈을 허용. 파일 경로나 SQL 쿼리에 유용. `@ "C:\Temp\Log.txt"`
- **`"""` (Raw String):** C# 11+ 도입. 따옴표(`"`)를 문자 그대로 쓸 수 있어 JSON/XML 처리에 최고.

### 💡 `"""` 예시

```csharp
string json = """
{
    "id": 1,
    "name": "Gemini",
    "description": "C#은 '진짜'입니다."
}
""";
```

---

## 3. Nullable Value Types (`T?`)

C#의 값 타입(`int`, `bool`, `struct`)은 원래 `null`이 될 수 없으나, `?`를 붙여 이를 허용할 수 있습니다.

- **표현:** `int? age = null;`
- **활용:** DB의 `NULL` 데이터나, 값이 아직 정해지지 않은 상태를 표현할 때 필수적입니다.
- **연산자:**
  - `??` (Null-coalescing): `val ?? 0` (null이면 0을 사용 - JS와 동일)
  - `?.` (Null-conditional): `obj?.Prop` (안전한 접근 - JS와 동일)

---

## 4. 익명 타입 (Anonymous Types)

클래스 정의 없이 즉석에서 객체를 생성합니다. JS의 객체 리터럴과 가장 유사하지만 **읽기 전용**입니다.

```csharp
// var가 필수적임 (타입 이름을 알 수 없기 때문)
var student = new { Name = "Charlie", Score = 95 };

// student.Score = 100; // 🔴 에러! 모든 속성은 ReadOnly
```

---

## 💡 메타 체크 (Meta-Check)

- [ ] `params`를 사용해 개수가 정해지지 않은 인자를 처리하는 함수를 짤 수 있는가?
- [ ] `out` 키워드를 사용해 여러 값을 반환하는 패턴을 이해하는가?
- [ ] JSON 데이터를 코드에 박을 때 왜 `"""` (Raw String)이 유리한지 설명할 수 있는가?
- [ ] `int?`와 일반 `int`의 결정적인 차이는 무엇인지 아는가?
