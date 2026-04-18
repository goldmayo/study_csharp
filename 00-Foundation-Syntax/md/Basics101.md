# C# 완전 기초 (The Bread and Butter)

이 문서는 C#을 처음 시작할 때 가장 먼저 마주치는 기본적인 문법 요소를 정리합니다.

---

### 1. 프로그램의 시작 (Top-level Statements)
최신 C#은 `Main` 메서드라는 껍데기를 만들지 않아도 파일 상단에 바로 코드를 작성하여 실행할 수 있습니다.

### 2. 기본 데이터 타입 (JS와의 차이점 중심)
| 타입 | 특징 | 표기 예시 |
| :--- | :--- | :--- |
| **int** | 4바이트 정수 | `int count = 10;` |
| **double** | 실수 (기본형) | `double rate = 0.5;` |
| **decimal** | **금융용 (초정밀)** | `decimal price = 9.99m;` |
| **bool** | 논리형 (`true`/`false`) | `bool ok = true;` |
| **char** | 문자 1개 (**작은따옴표**) | `char c = 'A';` |
| **string** | 문자열 (**큰따옴표**) | `string s = "Hello";` |

> ⚠️ **주의:** C#에서 `'A'`와 `"A"`는 완전히 다른 타입입니다.

---

### 3. 제어문 (Control Flow)
- **`if (조건) { } else { }`**: JS와 동일합니다.
- **`foreach (var item in list) { }`**: C#의 표준 컬렉션 순회 방식입니다.

---

### 4. 컬렉션 (Collections)
- **Array (`int[]`)**: 선언 시 크기가 고정됩니다.
- **List (`List<T>`)**: 동적으로 크기가 변하며, JS의 `Array`와 가장 유사합니다.

---

## 💡 메타 체크 (Meta-Check)
- [ ] 왜 돈 계산을 할 때 `double` 대신 `decimal`을 써야 하는지 알고 있는가?
- [ ] `'X'`와 `"X"`의 차이를 설명할 수 있는가?
- [ ] `foreach` 문법을 사용해 배열의 요소를 출력할 수 있는가?
