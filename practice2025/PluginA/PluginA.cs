using System;
using PluginLib;

namespace PluginA
{
    [PluginLoad]
    public class PluginA : IPlugin
    {
        public void Execute()
        {
            Console.WriteLine("Выполнение PluginA");
        }
    }
}