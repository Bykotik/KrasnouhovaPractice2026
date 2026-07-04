using System;
using PluginLib;

namespace PluginB
{
    [PluginLoad("PluginA")]
    public class PluginB : IPlugin
    {
        public void Execute()
        {
            Console.WriteLine("Выполнение PluginB (зависит от PluginA)");
        }
    }
}