using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace MetadataExtractor
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Использование: MetadataExtractor <путь_к_dll>");
                return;
            }

            string dllPath = args[0];

            if (!File.Exists(dllPath))
            {
                Console.WriteLine($"Файл не найден: {dllPath}");
                return;
            }

            Console.WriteLine($"Метаданные библиотеки: {Path.GetFileName(dllPath)}\n");

            try
            {
                Assembly assembly = Assembly.LoadFrom(dllPath);

                foreach (Type type in assembly.GetTypes())
                {
                    if (type.IsClass)
                    {
                        Console.WriteLine($"Класс: {type.Name}");

                        // 1. Атрибуты класса
                        var attrs = type.GetCustomAttributes(false);
                        if (attrs.Any())
                        {
                            Console.WriteLine("  Атрибуты:");
                            foreach (var attr in attrs)
                            {
                                Console.WriteLine($"    [{attr.GetType().Name}]");
                            }
                        }

                        // 2. Конструкторы
                        var ctors = type.GetConstructors();
                        foreach (var ctor in ctors)
                        {
                            Console.WriteLine($"  Конструктор: {ctor.Name}");
                            PrintParameters(ctor.GetParameters());
                        }

                        // 3. Методы
                        var methods = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic |
                                                      BindingFlags.Instance | BindingFlags.Static |
                                                      BindingFlags.DeclaredOnly);
                        foreach (var method in methods)
                        {
                            Console.WriteLine($"  Метод: {method.Name}");
                            PrintParameters(method.GetParameters());
                        }

                        Console.WriteLine(new string('-', 40));
                    }
                }
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"Файл DLL не найден: {ex.Message}");
            }
            catch (BadImageFormatException ex)
            {
                Console.WriteLine($"Неверный формат DLL (возможно, повреждён или несовместим): {ex.Message}");
            }
            catch (ReflectionTypeLoadException ex)
            {
                Console.WriteLine($"Ошибка загрузки типов из DLL: {ex.Message}");
                Console.WriteLine("Детали ошибок:");
                foreach (var loaderEx in ex.LoaderExceptions)
                {
                    Console.WriteLine($"  - {loaderEx.Message}");
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Нет доступа к файлу DLL: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неожиданная ошибка при загрузке DLL: {ex.Message}");
            }
        }

        static void PrintParameters(ParameterInfo[] parameters)
        {
            if (parameters.Any())
            {
                Console.WriteLine("    Параметры:");
                foreach (var param in parameters)
                {
                    Console.WriteLine($"      {param.Name} ({param.ParameterType.Name})");
                }
            }
            else
            {
                Console.WriteLine("    Параметры: нет");
            }
        }
    }
}