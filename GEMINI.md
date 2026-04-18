# Gemini CLI Context: C# Deep-Dive Master List

이 프로젝트는 3년 차 풀스택 개발자가 JavaScript/TypeScript 지식을 바탕으로 C#과 .NET 생태계의 근본 원리(시스템 콜, 메모리 관리, 고성능 설계)를 마스터하기 위한 학습 저장소입니다.

## 🎯 프로젝트 목적

- **JS/TS vs C# 비교:** 언어 설계 철학 및 런타임 동작 방식의 결정적 차이 이해.
- **성능 엔지니어링:** Zero-allocation, 비동기 상태 머신, 가비지 컬렉션(GC) 최적화 등 하부 구조 파악.
- **지식의 자산화:** 단순 구현을 넘어 벤치마크 결과와 트러블슈팅 과정을 기록하여 '심연' 노트 작성.

## 📂 디렉토리 구조 및 핵심 파일

- `CURRICULUM.md`: 학습 마스터 리스트 및 단계별 메타 체크 가이드라인.
- `00-Foundation-Syntax/`: 기초 문법 및 메모리 모델 실험 공간.
  - `ValueVsReference.cs`: `struct` vs `class` 메모리 할당 및 복사 동작 실험 코드.
  - `ValueVsReference.md`: 값 타입/참조 타입, 스택/힙, GC 동작 원리에 관한 Q&A 노트.

## 🛠️ 개발 환경 및 도구

- **Language:** C# 12.0 / 13.0+ (Latest)
- **Runtime:** .NET 8.0 (LTS) / 9.0+
- **Coding Style:** 최신 C# 기능을 적극 활용 (Top-level statements, Primary Constructors, File-scoped namespaces 등)
- **추천 도구:**
  - `sharplab.io`: C# 코드가 IL(중간 언어) 또는 JIT 컴파일된 기계어로 어떻게 변환되는지 확인.
  - `BenchmarkDotNet`: 코드 성능 및 메모리 할당량 정밀 측정.
  - `ILSpy`: 컴파일된 어셈블리 역컴파일 및 분석.

## 💡 Gemini CLI 협업 가이드라인

1. **코드 리뷰 중심:** 단순히 동작하는 코드를 짜는 것을 넘어, "이 코드를 `Span<T>`를 써서 제로 할당으로 리팩토링해줘"와 같은 성능 최적화 관점의 요청을 선호합니다.
2. **비교 분석:** 새로운 개념을 학습할 때 "JS의 이벤트 루프와 C#의 스레드 풀은 무엇이 다른가?"와 같은 비교 질문을 던지세요.
3. **오답 노트 자동화:** 학습 과정에서 발생한 질문과 답변은 `ValueVsReference.md`와 같이 마크다운 파일로 정리하여 기록을 남기도록 요청하세요.
4. **컴파일러적 사고:** 코드가 내부적으로 어떤 구조체(State Machine)를 만드는지, 메모리 어느 영역(Stack/Heap)에 사는지에 대한 설명을 포함하도록 하세요.

---
*이 파일은 Gemini CLI의 인스트럭션 컨텍스트로 사용됩니다.*
