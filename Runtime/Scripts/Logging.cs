using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using JetBrains.Annotations;
using UnityEngine;

public class Logging : MonoBehaviour
{
    private static bool s_isDirty;
    private static bool s_isWriting;

    private static readonly List<LogData> s_dataToWrite = new();

    private static string s_filePath;
    
    private void Awake()
    {
        s_filePath = Path.Combine(ReadPath(), $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt");
    }

    public static void Log(LogData data)
    {
        s_dataToWrite.Add(data);
        s_isDirty = true;
            
        if (!s_isWriting)
            _ = WriteLog();
    }

    public static void LogEvent(string eventName, [CanBeNull] string objectIdentifier, GameObject loggingObject)
    {
        Log(new LogData(DataType.Event, eventName, objectIdentifier, string.Empty, loggingObject));
    }

    private static async Task WriteLog()
    {
        s_isWriting = true;
        
        if (!File.Exists(s_filePath))
            File.Create(s_filePath).Close();
            
        while (s_isDirty)
        {
            var temp = new List<string>(s_dataToWrite.Select(x => x.ToString()));
            s_dataToWrite.Clear();
            s_isDirty = false;

            await File.AppendAllLinesAsync(s_filePath, temp);
        }
            
        s_isWriting = false;
    }

    public static string ReadPath()
    {
        var configPath = Path.Combine(Application.persistentDataPath, "logConfig.json");

        LoggingConfig config;
        
        if (!File.Exists(configPath))
        {
            config = new LoggingConfig
            {
                path = Path.Combine(Application.persistentDataPath, "Logging Data")
            };
            
            Directory.CreateDirectory(config.path);

            File.WriteAllText(configPath, JsonUtility.ToJson(config));
        }
        else
        {
            var json = File.ReadAllText(configPath);
            config = JsonUtility.FromJson<LoggingConfig>(json);
        }

        return config.path;
    }
}
