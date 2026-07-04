using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace task11
{
    public static class CalculatorGenerator
    {
        public static ICalculator CreateCalculator()
        {
            string sourceCode = @"
using System;

namespace Generated
{
    public class Calculator : task11.ICalculator
    {
        public int Add(int a, int b) => a + b;
        public int Minus(int a, int b) => a - b;
        public int Mul(int a, int b) => a * b;
        public int Div(int a, int b) => a / b;
    }
}";

            var syntaxTree = CSharpSyntaxTree.ParseText(sourceCode);

            var references = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location))
                .Select(a => MetadataReference.CreateFromFile(a.Location))
                .Cast<MetadataReference>()
                .ToList();

            references.Add(MetadataReference.CreateFromFile(typeof(ICalculator).Assembly.Location));

            var compilation = CSharpCompilation.Create(
                "GeneratedCalculator",
                new[] { syntaxTree },
                references,
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));


            using var ms = new MemoryStream();
            var result = compilation.Emit(ms);

            if (!result.Success)
            {
                var errors = string.Join("\n", result.Diagnostics
                    .Where(d => d.Severity == DiagnosticSeverity.Error));
                throw new InvalidOperationException($"Ошибка компиляции:\n{errors}");
            }


            ms.Seek(0, SeekOrigin.Begin);
            var assembly = Assembly.Load(ms.ToArray());
            var type = assembly.GetType("Generated.Calculator");

            if (type == null)
                throw new InvalidOperationException("Класс Calculator не найден в сгенерированной сборке");

            var instance = Activator.CreateInstance(type);
            return (ICalculator)instance;
        }
    }
}