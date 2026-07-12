using System;
using System.Linq;
using System.Reflection;

namespace task07
{
    public static class ReflectionHelper
    {
        public static void PrintTypeInfo(Type type)
        {
            var displayNameAttr = type.GetCustomAttribute<DisplayNameAttribute>();
            if (displayNameAttr != null)
            {
                Console.WriteLine($"Отображаемое имя класса: {displayNameAttr.DisplayName}");
            }

            var versionAttr = type.GetCustomAttribute<VersionAttribute>();
            if (versionAttr != null)
            {
                Console.WriteLine($"Версия класса: {versionAttr.Major}.{versionAttr.Minor}");
            }

            Console.WriteLine("Методы:");
            foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                var attr = method.GetCustomAttribute<DisplayNameAttribute>();
                if (attr != null)
                {
                    Console.WriteLine($"  {method.Name}: {attr.DisplayName}");
                }
            }

            Console.WriteLine("Свойства:");
            foreach (var prop in type.GetProperties())
            {
                var attr = prop.GetCustomAttribute<DisplayNameAttribute>();
                if (attr != null)
                {
                    Console.WriteLine($"  {prop.Name}: {attr.DisplayName}");
                }
            }
        }
    }
}