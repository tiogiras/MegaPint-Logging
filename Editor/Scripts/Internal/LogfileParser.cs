#if UNITY_EDITOR
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace MegaPint.Editor.Scripts.Internal
{
    public static class LogfileParser
    {
        public static event Action<string> subProcessStarted;
        public static event Action<string> parsingFailed;
        public static event Action<ParsedLogfile> parsingFinished;

        private const int _LOADING_SCREEN_GUI_REFRESH_RATE = 33;
        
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

            var stopwatch = Stopwatch.StartNew();
            
            try
            {
                for (var i = 0; i < lines.Length; i++)
                {
                    currentEntry = i;
                    var line = lines[i];

                    if (i == 0 || stopwatch.ElapsedMilliseconds >= _LOADING_SCREEN_GUI_REFRESH_RATE)
                    {
                        subProcessStarted?.Invoke($"Reading log entry {i}/{lineCount}...");
                        
                        await Task.Yield();
                        stopwatch.Restart();
                    }
                    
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
            
            var result = new ParsedLogfile(entries);

            subProcessStarted?.Invoke("Processing log entries...");
            
            var (success, calcError) = await result.Calculate();

            if (!success)
            {
                parsingFailed?.Invoke($"Failed while processing log entries: {calcError}");
                return;
            }
            
            parsingFinished?.Invoke(result);
        }
    }
}

#endif