using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using PluginLib;

namespace PluginHost
{
    class Program
    {
        static void Main(string[] args)
        {
            string pluginsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins");

            Console.WriteLine($"Загрузка плагинов из: {pluginsFolder}\n");

            if (!Directory.Exists(pluginsFolder))
            {
                Console.WriteLine($"Папка плагинов не найдена: {pluginsFolder}");
                return;
            }

            var dllFiles = Directory.GetFiles(pluginsFolder, "*.dll");
            Console.WriteLine($"Найдено DLL: {dllFiles.Length}\n");

            var plugins = new List<(Type type, PluginLoadAttribute attribute)>();

            foreach (var dll in dllFiles)
            {
                try
                {
                    var assembly = Assembly.LoadFrom(dll);
                    foreach (var type in assembly.GetTypes())
                    {
                        var attr = type.GetCustomAttribute<PluginLoadAttribute>();
                        if (attr != null && typeof(IPlugin).IsAssignableFrom(type) && !type.IsAbstract)
                        {
                            plugins.Add((type, attr));
                            Console.WriteLine($"Обнаружен плагин: {type.Name} (из {Path.GetFileName(dll)})");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка загрузки {dll}: {ex.Message}");
                }
            }

            Console.WriteLine($"\nВсего плагинов: {plugins.Count}\n");

            var sortedPlugins = TopologicalSort(plugins);

            Console.WriteLine("Выполнение плагинов\n");
            foreach (var (type, attr) in sortedPlugins)
            {
                Console.WriteLine($"Загрузка: {type.Name}");
                var instance = Activator.CreateInstance(type) as IPlugin;
                if (instance != null)
                {
                    instance.Execute();
                }
                else
                {
                    Console.WriteLine($"Не удалось создать экземпляр {type.Name}");
                }
                Console.WriteLine();
            }

            Console.WriteLine("Все плагины выполнены");
        }

        static List<(Type type, PluginLoadAttribute attribute)> TopologicalSort(
            List<(Type type, PluginLoadAttribute attribute)> plugins)
        {
            var sorted = new List<(Type type, PluginLoadAttribute attribute)>();
            var visited = new HashSet<string>();
            var visiting = new HashSet<string>();

            foreach (var plugin in plugins)
            {
                Visit(plugin, plugins, sorted, visited, visiting);
            }

            return sorted;
        }

        static void Visit(
            (Type type, PluginLoadAttribute attribute) plugin,
            List<(Type type, PluginLoadAttribute attribute)> plugins,
            List<(Type type, PluginLoadAttribute attribute)> sorted,
            HashSet<string> visited,
            HashSet<string> visiting)
        {
            var name = plugin.type.Name;

            if (visited.Contains(name))
                return;

            if (visiting.Contains(name))
                throw new InvalidOperationException($"Циклическая зависимость: {name}");

            visiting.Add(name);

            foreach (var dep in plugin.attribute.Dependencies)
            {
                var depPlugin = plugins.FirstOrDefault(p => p.type.Name == dep);
                if (depPlugin.type != null)
                {
                    Visit(depPlugin, plugins, sorted, visited, visiting);
                }
            }

            visiting.Remove(name);
            visited.Add(name);
            sorted.Add(plugin);
        }
    }
}