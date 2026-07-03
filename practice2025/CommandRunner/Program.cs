using System;
using System.Reflection;
using CommandLib;

Console.WriteLine("Динамическая загрузка команд");

var dllPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "FileSystemCommands", "bin", "Debug", "net8.0", "FileSystemCommands.dll");

if (!File.Exists(dllPath))
{
    Console.WriteLine($"DLL не найдена: {dllPath}");
    return;
}


var assembly = Assembly.LoadFrom(dllPath);

var commandTypes = assembly.GetTypes()
    .Where(t => typeof(ICommand).IsAssignableFrom(t) && !t.IsInterface);

foreach (var commandType in commandTypes)
{
    Console.WriteLine($"\nЗагрузка команды: {commandType.Name}");

    ICommand command = null;

    if (commandType.Name == "DirectorySizeCommand")
    {
        command = (ICommand)Activator.CreateInstance(commandType, Environment.CurrentDirectory);
    }
    else if (commandType.Name == "FindFilesCommand")
    {
        command = (ICommand)Activator.CreateInstance(commandType, Environment.CurrentDirectory, "*.cs");
    }

    if (command != null)
    {
        command.Execute();
    }
}

Console.WriteLine("\nЗавершено");