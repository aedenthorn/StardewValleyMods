using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using StardewValley;
using System;

namespace CLCSharp
{
    public partial class ModEntry
    {
        
        private async void ParseCommand(string command, string[] args)
        {
            var a = string.Join(" ", args);
            SMonitor.Log($"Evaluating expression:\n{a}");
            try
            {
                object result = await CSharpScript.EvaluateAsync($"return {a};", ScriptOptions.Default.WithReferences(typeof(Game1).Assembly, typeof(StardewModdingAPI.Constants).Assembly).WithImports("StardewValley", "System"));
                if(result is not null)
                {
                    SMonitor.Log(result.ToString(), StardewModdingAPI.LogLevel.Info);
                }
            }
            catch(Exception e)
            {
                try
                {
                    object result = await CSharpScript.EvaluateAsync($"{a};", ScriptOptions.Default.WithReferences(typeof(Game1).Assembly, typeof(StardewModdingAPI.Constants).Assembly).WithImports("StardewValley", "System"));
                    if (result is not null)
                    {
                        SMonitor.Log(result.ToString(), StardewModdingAPI.LogLevel.Info);
                    }
                }
                catch
                {
                    SMonitor.Log(e.ToString(), StardewModdingAPI.LogLevel.Warn);
                }
            }
        }

    }
}