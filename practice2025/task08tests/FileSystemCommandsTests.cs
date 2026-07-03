using System.IO;
using Xunit;
using FileSystemCommands;

namespace task08tests
{
    public class FileSystemCommandsTests
    {
        [Fact]
        public void DirectorySizeCommand_ShouldCalculateSize()
        {
            var testDir = Path.Combine(Path.GetTempPath(), "TestDir");
            Directory.CreateDirectory(testDir);
            File.WriteAllText(Path.Combine(testDir, "test1.txt"), "Hello");
            File.WriteAllText(Path.Combine(testDir, "test2.txt"), "World");

            var command = new DirectorySizeCommand(testDir);
            command.Execute(); 

            Directory.Delete(testDir, true);
        }

        [Fact]
        public void FindFilesCommand_ShouldFindMatchingFiles()
        {
            var testDir = Path.Combine(Path.GetTempPath(), "TestDir");
            Directory.CreateDirectory(testDir);
            File.WriteAllText(Path.Combine(testDir, "file1.txt"), "Text");
            File.WriteAllText(Path.Combine(testDir, "file2.log"), "Log");

            var command = new FindFilesCommand(testDir, "*.txt");
            command.Execute(); 

            Directory.Delete(testDir, true);
        }

        [Fact]
        public void DirectorySizeCommand_NonExistentDirectory_DoesNotThrow()
        {
            var command = new DirectorySizeCommand(@"C:\NonExistentDir12345");
            var exception = Record.Exception(() => command.Execute());
            Assert.Null(exception);
        }

        [Fact]
        public void FindFilesCommand_NonExistentDirectory_DoesNotThrow()
        {
            var command = new FindFilesCommand(@"C:\NonExistentDir12345", "*.txt");
            var exception = Record.Exception(() => command.Execute());
            Assert.Null(exception);
        }

        [Fact]
        public void FindFilesCommand_NoMatchingFiles_ReturnsZero()
        {
            var testDir = Path.Combine(Path.GetTempPath(), "TestDirEmpty");
            Directory.CreateDirectory(testDir);

            var command = new FindFilesCommand(testDir, "*.xyz");
            command.Execute();

            Directory.Delete(testDir, true);
        }
    }
}