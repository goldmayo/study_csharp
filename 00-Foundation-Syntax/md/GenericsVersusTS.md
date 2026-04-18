# C# 제네릭 vs TypeScript 제네릭

C#의 제네릭은 단순히 코드를 재사용하기 위한 도구가 아니라, **런타임 성능 최적화**와 직결되는 핵심 기술입니다.

---

### 1. 결정적 차이: Reification vs Erasure

| 특징 | TypeScript (Type Erasure) | C# (Reification) |
| :--- | :--- | :--- |
| **타입 정보 유지** | 컴파일 시 제거됨 (JS에는 없음) | **런타임(CLR)에도 유지됨** |
| **런타임 체크** | 불가능 (`instanceof List`만 가능) | **가능 (`typeof(T)` 사용 가능)** |
| **성능 최적화** | 없음 (런타임엔 그냥 Object/Array) | **Value Type의 경우 전용 기계어 생성** |

---

### 2. 제네릭이 성능에 미치는 영향 (Boxing)

C#에서 제네릭이 중요한 가장 큰 이유는 **Boxing(박싱)** 방지입니다.

- **Non-Generic (`ArrayList` 등):**
    - 모든 데이터를 `object`로 취급.
    - `int`(Value Type)를 넣을 때 힙 메모리에 할당하고 복사하는 **Boxing** 발생.
    - 꺼낼 때 다시 원래 타입으로 돌리는 **Unboxing** 발생. -> **느림!**
- **Generic (`List<T>`):**
    - `T`가 `int`라면 런타임에 `int` 전용 저장 공간을 만듦.
    - Boxing 없이 스택 값을 직접 핸들링. -> **매우 빠름!**

---

### 3. 제약 조건 (Constraints)

C#은 제네릭에 들어올 수 있는 타입을 엄격하게 제한할 수 있습니다.

- `where T : class` (참조 타입만)
- `where T : struct` (값 타입만)
- `where T : new()` (기본 생성자가 있는 타입만)
- `where T : IMyInterface` (특정 인터페이스 구현체만)

---

## 💡 메타 체크 (Meta-Check)
- [ ] `List<int>`가 `ArrayList`보다 왜 빠른지 메모리 관점에서 설명할 수 있는가?
- [ ] TS에서 안 되는 `typeof(T)`가 C#에서는 왜 가능한지 이유를 아는가?
