using System;
using System.IO;
using System.Linq;
using CommandLib;

namespace FileSystemCommands
{
    public class FindFilesCommand : ICommand
    {
        private readonly string _directoryPath;
        private readonly string _pattern;

        public FindFilesCommand(string directoryPath, string pattern)
        {
            _directoryPath = directoryPath;
            _pattern = pattern;
        }

        public void Execute()
        {
            if (!Directory.Exists(_directoryPath))
            {
                Console.WriteLine($"Каталог {_directoryPath} не найден.");
                return;
            }

            var files = Directory.GetFiles(_directoryPath, _pattern, SearchOption.AllDirectories);

            Console.WriteLine($"Найдено файлов: {files.Length}");
            foreach (var file in files)
            {
                Console.WriteLine($"  {file}");
            }
        }
    }
}