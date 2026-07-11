using System;
using System.Collections.Generic;
using System.IO;
using task13;

Console.WriteLine("Демонстрация сериализации Student в JSON\n");

var student = new Student
{
    FirstName = "Иван",
    LastName = "Иванов",
    BirthDate = new DateTime(2000, 5, 15),
    Grades = new List<Subject>
    {
        new Subject { Name = "Математика", Grade = 5 },
        new Subject { Name = "Физика", Grade = 4 },
        new Subject { Name = "Химия", Grade = 3 }
    }
};

Console.WriteLine($"Создан студент: {student.FirstName} {student.LastName}");
Console.WriteLine($"Дата рождения: {student.BirthDate:dd.MM.yyyy}");
Console.WriteLine($"Предметов: {student.Grades.Count}\n");

Console.WriteLine("--- Сериализация в JSON ---");
var json = StudentSerializer.Serialize(student);
Console.WriteLine(json);

Console.WriteLine("--- Десериализация из JSON ---");
var deserialized = StudentSerializer.Deserialize(json);
Console.WriteLine($"Восстановлен: {deserialized.FirstName} {deserialized.LastName}");
Console.WriteLine($"Дата рождения: {deserialized.BirthDate:dd.MM.yyyy}\n");

var filePath = Path.Combine(Path.GetTempPath(), "student.json");
Console.WriteLine($"--- Сохранение в файл: {filePath} ---");
StudentSerializer.SaveToFile(student, filePath);
Console.WriteLine("Файл сохранён!\n");

Console.WriteLine("--- Загрузка из файла ---");
var loaded = StudentSerializer.LoadFromFile(filePath);
Console.WriteLine($"Загружен: {loaded.FirstName} {loaded.LastName}");
Console.WriteLine($"Предметов: {loaded.Grades.Count}\n");

Console.WriteLine("--- Игнорирование null-значений ---");
var studentWithNull = new Student
{
    FirstName = "Пётр",
    LastName = "Петров",
    BirthDate = new DateTime(1999, 1, 1),
    Grades = null 
};
var jsonWithNull = StudentSerializer.Serialize(studentWithNull);
Console.WriteLine(jsonWithNull);
Console.WriteLine("(Поле Grades отсутствует в JSON, так как оно null)\n");

Console.WriteLine("--- Валидация при десериализации ---");
try
{
    var invalidJson = @"{""FirstName"":"""",""LastName"":""Сидоров"",""BirthDate"":""01.01.2000""}";
    StudentSerializer.Deserialize(invalidJson);
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка валидации (ожидаемо): {ex.Message}");
}

Console.WriteLine("\n Демонстрация завершена ");