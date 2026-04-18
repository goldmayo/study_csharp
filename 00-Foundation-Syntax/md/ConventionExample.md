# C# Convention

C#은 JavaScript나 React에 비해 관습(Convention)이 매우 엄격하고 보수적인 편입니다. 마이크로소프트가 공식적으로 가이드를 빡빡하게 잡아놓았기 때문인데, 이걸 지키지 않으면 "C# 답지 못한 코드"라는 소리를 듣기 딱 좋습니다.

React 개발자 입장에서 가장 체감될 만한 **C# 핵심 컨벤션과 권장 패턴**을 정리해 드릴게요.

---

## 1. 명명 규칙 (Naming Conventions)

가장 큰 차이는 **대문자(PascalCase)의 사용 범위**입니다. C#은 거의 모든 곳에 파스칼 케이스를 씁니다.

| 대상 | 규칙 | 예시 | 비고 |
| :--- | :--- | :--- | :--- |
| **Class, Struct, Interface** | **PascalCase** | `UserProfile`, `IUserRepository` | 인터페이스는 무조건 **`I`**로 시작 |
| **Method** | **PascalCase** | `GetName()`, `SaveDataAsync()` | JS의 camelCase와 가장 큰 차이 |
| **Property** | **PascalCase** | `public int Age { get; set; }` | 외부로 노출되는 속성은 대문자 |
| **Local Variable, Parameter** | **camelCase** | `orderCount`, `userId` | 함수 내부 변수나 매개변수 |
| **Private Field** | **_camelCase** | `private readonly int _maxCount;` | 클래스 내부 변수는 **언더바(`_`)** 필수 |
| **Enum** | **PascalCase** | `UserRole.Admin` | 열거형 타입과 그 값 모두 대문자 |

---

## 2. 코드 스타일 (Syntactic Conventions)

JS/TS 쓰다가 C# 오면 가장 어색한 게 **중괄호(`{}`)의 위치**입니다.

* **Allman Style (K&R 아님):** 중괄호를 다음 줄에 내립니다. React에서 `const func = () => {` 하던 습관을 버려야 합니다.

    ```csharp
    // C# 표준
    public void MyMethod()
    {
        if (isValid)
        {
            // 로직
        }
    }
    ```

* **비동기 메서드 접미사:** `async`로 선언된 메서드는 이름 뒤에 반드시 **`Async`**를 붙입니다. (예: `GetDataAsync`)
* **`var` 키워드:** 타입을 명확히 알 수 있을 때만 사용합니다. (`var user = new User();`는 OK, `var data = GetData();`는 가급적 지양 - 타입을 명시하는 걸 선호함)

---

## 3. 파일 및 프로젝트 구조

* **1파일 1클래스:** 파일 하나에 클래스 하나만 두는 것이 원칙입니다. 파일명은 클래스명과 완전히 일치해야 합니다. (`UserService.cs` 안에는 `UserService` 클래스만 존재)
* **폴더 구조:** 폴더명은 곧 **네임스페이스(Namespace)**가 됩니다.
  * `Services/AuthService.cs` 파일의 네임스페이스는 `MyProject.Services`가 됩니다.
* **Interface 분리:** 구현체와 인터페이스를 같은 폴더에 두거나, `Interfaces` 폴더를 따로 만들어 관리합니다.

---

## 4. C#에서 권장하는 패턴 (Best Practices)

**① 생성자 주입 (Constructor Injection)**
ASP.NET Core는 DI(의존성 주입)가 기본입니다. 클래스 내부에서 `new`로 객체를 만드는 건 죄악 취급받습니다. 무조건 생성자로 주입받으세요.

```csharp
private readonly ILogger _logger;
public MyService(ILogger logger) => _logger = logger;
```

**② LINQ 사용 (JS의 배열 내장 함수 대응)**
`for`, `foreach` 대신 LINQ를 사용해 선언적으로 코딩하세요.

* `filter` → `Where`
* `map` → `Select`
* `find` → `FirstOrDefault`

**③ 예외 처리 (Exception Handling)**
JS처럼 `try-catch`로 로직을 제어하기보다, **'예외적인 상황(진짜 에러)'**에만 catch를 씁니다. 로직상의 분기는 `if`나 패턴 매칭으로 처리하는 것이 성능상 이롭습니다.

---

## 💡 꿀팁: 자동 수정 도구 활용

C#은 컨벤션이 워낙 확고해서 도구의 도움을 받는 게 가장 빠릅니다.

1. **`.editorconfig` 파일:** 프로젝트 루트에 두면 Visual Studio나 Rider가 알아서 컨벤션을 맞춰줍니다. (MS 공식 템플릿 존재)
2. **IDE 기능:** Visual Studio에서 `Ctrl + K, D`를 누르면 전체 코드 서식이 컨벤션에 맞게 자동 정렬됩니다.

React의 자유분방함에 익숙하시겠지만, C#의 이 깐깐한 규칙들에 익숙해지면 오히려 대규모 프로젝트에서 코드를 읽을 때 인지 부하가 확 줄어드는 걸 느끼실 거예요.

먼저 **PascalCase 메서드명**과 **중괄호 줄 바꿈**부터 손에 익혀보시는 건 어떨까요? 가장 먼저 적용해 보고 싶은 규칙이 있으신가요?
