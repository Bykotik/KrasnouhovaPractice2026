using System;
using System.IO;
using System.Linq;
using CommandLib;

namespace FileSystemCommands
{
    public class DirectorySizeCommand : ICommand
    {
        private readonly string _directoryPath;

        public DirectorySizeCommand(string directoryPath)
        {
            _directoryPath = directoryPath;
        }

        public void Execute()
        {
            if (!Directory.Exists(_directoryPath))
            {
                Console.WriteLine($"Каталог {_directoryPath} не найден.");
                return;
            }

            var size = CalculateDirectorySize(_directoryPath);
            Console.WriteLine($"Размер каталога {_directoryPath}: {size} байт");
        }

        private long CalculateDirectorySize(string path)
        {
            try
            {
                var files = Directory.GetFiles(path, "*", SearchOption.AllDirectories);
                return files.Sum(file => new FileInfo(file).Length);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при вычислении размера: {ex.Message}");
                return 0;
            }
        }
    }
}