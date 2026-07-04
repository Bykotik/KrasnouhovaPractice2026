using System;
using PluginLib;

namespace PluginC
{
    [PluginLoad("PluginB")]
    public class PluginC : IPlugin
    {
        public void Execute()
        {
            Console.WriteLine("Выполнение PluginC (зависит от PluginB)");
        }
    }
}