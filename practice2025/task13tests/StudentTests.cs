using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Xunit;
using task13;

namespace task13tests
{
    public class StudentTests
    {
        private Student CreateTestStudent()
        {
            return new Student
            {
                FirstName = "Иван",
                LastName = "Иванов",
                BirthDate = new DateTime(2000, 5, 15),
                Grades = new List<Subject>
                {
                    new Subject { Name = "Математика", Grade = 5 },
                    new Subject { Name = "Физика", Grade = 4 }
                }
            };
        }

        [Fact]
        public void Serialize_ShouldReturnValidJson()
        {
            var student = CreateTestStudent();
            var json = StudentSerializer.Serialize(student);

            Assert.NotNull(json);
            Assert.Contains("Иван", json);
            Assert.Contains("Иванов", json);
            Assert.Contains("15.05.2000", json);
        }

        [Fact]
        public void Serialize_ShouldIgnoreNullValues()
        {
            var student = new Student
            {
                FirstName = "Тест",
                LastName = "Тестов",
                BirthDate = DateTime.Now,
                Grades = null
            };

            var json = StudentSerializer.Serialize(student);
            Assert.DoesNotContain("\"Grades\"", json);
        }

        [Fact]
        public void Deserialize_ShouldReturnStudent()
        {
            var student = CreateTestStudent();
            var json = StudentSerializer.Serialize(student);
            var deserialized = StudentSerializer.Deserialize(json);

            Assert.Equal(student.FirstName, deserialized.FirstName);
            Assert.Equal(student.LastName, deserialized.LastName);
            Assert.Equal(student.BirthDate, deserialized.BirthDate);
            Assert.Equal(student.Grades.Count, deserialized.Grades.Count);
        }

        [Fact]
        public void Deserialize_ShouldThrowOnInvalidJson()
        {
            Assert.Throws<ArgumentException>(() => StudentSerializer.Deserialize(""));
            Assert.Throws<ArgumentException>(() => StudentSerializer.Deserialize("   "));
        }

        [Fact]
        public void Deserialize_ShouldThrowOnInvalidDateFormat()
        {
            var json = @"{""FirstName"":""Иван"",""LastName"":""Иванов"",""BirthDate"":""2000-05-15""}";
            Assert.Throws<JsonException>(() => StudentSerializer.Deserialize(json));
        }

        [Fact]
        public void Deserialize_ShouldThrowOnValidation()
        {
            var json = @"{""FirstName"":"""",""LastName"":""Иванов"",""BirthDate"":""15.05.2000""}";
            Assert.Throws<System.ComponentModel.DataAnnotations.ValidationException>(() =>
                StudentSerializer.Deserialize(json));
        }

        [Fact]
        public void SaveToFile_ShouldCreateFile()
        {
            var student = CreateTestStudent();
            var filePath = Path.GetTempFileName();

            try
            {
                StudentSerializer.SaveToFile(student, filePath);
                Assert.True(File.Exists(filePath));
                var content = File.ReadAllText(filePath);
                Assert.Contains("Иван", content);
            }
            finally
            {
                File.Delete(filePath);
            }
        }

        [Fact]
        public void LoadFromFile_ShouldReturnStudent()
        {
            var student = CreateTestStudent();
            var filePath = Path.GetTempFileName();

            try
            {
                StudentSerializer.SaveToFile(student, filePath);
                var loaded = StudentSerializer.LoadFromFile(filePath);

                Assert.Equal(student.FirstName, loaded.FirstName);
                Assert.Equal(student.LastName, loaded.LastName);
            }
            finally
            {
                File.Delete(filePath);
            }
        }

        [Fact]
        public void LoadFromFile_ShouldThrowOnNonExistentFile()
        {
            Assert.Throws<FileNotFoundException>(() =>
                StudentSerializer.LoadFromFile("nonexistent.json"));
        }

        [Fact]
        public void Serialize_ShouldHandleEmptyGradesList()
        {
            var student = new Student
            {
                FirstName = "Тест",
                LastName = "Тестов",
                BirthDate = DateTime.Now,
                Grades = new List<Subject>()
            };

            var json = StudentSerializer.Serialize(student);
            var deserialized = StudentSerializer.Deserialize(json);

            Assert.Empty(deserialized.Grades);
        }

        [Fact]
        public void Deserialize_ShouldHandleMultipleSubjects()
        {
            var student = CreateTestStudent();
            student.Grades.Add(new Subject { Name = "Химия", Grade = 3 });

            var json = StudentSerializer.Serialize(student);
            var deserialized = StudentSerializer.Deserialize(json);

            Assert.Equal(3, deserialized.Grades.Count);
            Assert.Contains(deserialized.Grades, s => s.Name == "Химия");
        }
    }
}