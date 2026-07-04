using System;
using System.Linq;
using System.Reflection;
using Xunit;
using PluginLib;

namespace task10tests
{
    public class PluginTests
    {
        [Fact]
        public void PluginLoadAttribute_CanBeAppliedToClass()
        {
            var type = typeof(TestPlugin);
            var attr = type.GetCustomAttribute<PluginLoadAttribute>();
            Assert.NotNull(attr);
        }

        [Fact]
        public void PluginLoadAttribute_StoresDependencies()
        {
            var type = typeof(DependentPlugin);
            var attr = type.GetCustomAttribute<PluginLoadAttribute>();
            Assert.NotNull(attr);
            Assert.Contains("TestPlugin", attr.Dependencies);
        }

        [Fact]
        public void PluginLoadAttribute_NoDependencies()
        {
            var type = typeof(TestPlugin);
            var attr = type.GetCustomAttribute<PluginLoadAttribute>();
            Assert.NotNull(attr);
            Assert.Empty(attr.Dependencies);
        }

        [Fact]
        public void TestPlugin_ImplementsIPlugin()
        {
            var plugin = new TestPlugin();
            Assert.IsAssignableFrom<IPlugin>(plugin);
        }

        [Fact]
        public void TestPlugin_Execute_DoesNotThrow()
        {
            var plugin = new TestPlugin();
            var exception = Record.Exception(() => plugin.Execute());
            Assert.Null(exception);
        }

        [Fact]
        public void DependentPlugin_Execute_DoesNotThrow()
        {
            var plugin = new DependentPlugin();
            var exception = Record.Exception(() => plugin.Execute());
            Assert.Null(exception);
        }

        [PluginLoad]
        public class TestPlugin : IPlugin
        {
            public void Execute() { }
        }

        [PluginLoad("TestPlugin")]
        public class DependentPlugin : IPlugin
        {
            public void Execute() { }
        }
    }
}