using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace task13
{
    public static class StudentSerializer
    {
        private static JsonSerializerOptions GetOptions()
        {
            return new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                Converters = { new CustomDateTimeConverter() },
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
        }

        public static string Serialize(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            return JsonSerializer.Serialize(student, GetOptions());
        }

        public static Student Deserialize(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new ArgumentException("JSON строка не может быть пустой", nameof(json));

            var student = JsonSerializer.Deserialize<Student>(json, GetOptions());

            if (student == null)
                throw new JsonException("Не удалось десериализовать JSON в объект Student");

            Validate(student);

            return student;
        }

        public static void SaveToFile(Student student, string filePath)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым", nameof(filePath));

            var json = Serialize(student);
            File.WriteAllText(filePath, json);
        }

        public static Student LoadFromFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым", nameof(filePath));
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл не найден: {filePath}");

            var json = File.ReadAllText(filePath);
            return Deserialize(json);
        }

        private static void Validate(Student student)
        {
            var context = new ValidationContext(student);
            var results = new List<ValidationResult>();

            if (!Validator.TryValidateObject(student, context, results, true))
            {
                var errors = string.Join("; ", results.ConvertAll(r => r.ErrorMessage));
                throw new ValidationException($"Ошибка валидации: {errors}");
            }

            if (student.Grades != null)
            {
                foreach (var subject in student.Grades)
                {
                    var subjectContext = new ValidationContext(subject);
                    var subjectResults = new List<ValidationResult>();
                    if (!Validator.TryValidateObject(subject, subjectContext, subjectResults, true))
                    {
                        var errors = string.Join("; ", subjectResults.ConvertAll(r => r.ErrorMessage));
                        throw new ValidationException($"Ошибка валидации предмета: {errors}");
                    }
                }
            }
        }
    }
}