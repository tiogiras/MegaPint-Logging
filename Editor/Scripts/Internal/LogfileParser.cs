#if UNITY_EDITOR
using System;
using System.IO;
using System.Threading.Tasks;

namespace MegaPint.Editor.Scripts.Internal
{
    public static class LogfileParser
    {
        public static event Action<string> subProcessStarted;
        public static event Action<string> parsingFailed;
        public static event Action parsingFinished;
        
        public static void Parse(string path)
        {
            _ = ParseAsync(path);
        }

        private static async Task ParseAsync(string path)
        {
            subProcessStarted?.Invoke("Reading file...");

            string[] lines;
            
            try
            {
                lines = await File.ReadAllLinesAsync(path);
            }
            catch (Exception e)
            {
                parsingFailed?.Invoke($"Could not read file:\n{e.Message}");
                return;
            }
            
            var lineCount = lines.Length;
            var entries = new LogData[lineCount];
            var currentEntry = 0;
            
            try
            {
                for (var i = 0; i < lines.Length; i++)
                {
                    currentEntry = i;
                    var line = lines[i];
                    
                    subProcessStarted?.Invoke($"Reading log entry {i}/{lineCount}...");

                    if (!LogData.FromString(line, out var data, out var error))
                    {
                        parsingFailed?.Invoke($"Could not read log entry {i} ({error})");
                        return;
                    }

                    entries[i] = data;
                }
            }
            catch (Exception e)
            {
                parsingFailed?.Invoke($"Could not read log entry {currentEntry} ({e.Message})");
                return;
            }
            
            parsingFinished?.Invoke();
        }
    }
}

#endif