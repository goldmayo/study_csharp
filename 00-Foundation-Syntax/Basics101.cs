using System;
using System.Collections.Generic;

// --- 1. 변수 선언과 기본 타입 ---
int age = 25;
double height = 175.5;
decimal salary = 5000.50m; // decimal은 숫자 뒤에 'm'을 붙여야 함 (Money의 m)
bool isDeveloper = true;
string greeting = "Hello C#";
char grade = 'A';

Console.WriteLine($"{greeting}! Age: {age}, Grade: {grade}");

// --- 2. 조건문 (if-else) ---
if (age >= 20)
{
    Console.WriteLine("성인입니다.");
}
else
{
    Console.WriteLine("미성년자입니다.");
}

// --- 3. 반복문 (for, foreach) ---
Console.WriteLine("\n--- For Loop ---");
for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"Step: {i}");
}

Console.WriteLine("\n--- Foreach Loop (Standard in C#) ---");
string[] languages = { "C#", "JS", "TS" };
foreach (string lang in languages)
{
    Console.WriteLine($"I know {lang}");
}

// --- 4. 컬렉션 (List) - JS의 Array와 유사 ---
List<string> techStack = new List<string> { "React", "Node" };
techStack.Add("ASP.NET Core");
Console.WriteLine($"\nTech Count: {techStack.Count}");
