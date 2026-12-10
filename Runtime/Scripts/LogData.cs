using System;
using System.Globalization;
using JetBrains.Annotations;
using UnityEngine;

public class LogData
{
    public string Data {get; }
    public DataType DataType { get; }
    public string LogIdentifier { get; }
    public string ObjectIdentifier { get; }
    public DateTime Timestamp { get; }

    private LogData(DataType type, string logIdentifier, string objectIdentifier, DateTime timestamp, string data)
    {
        DataType = type;
        LogIdentifier = logIdentifier;
        ObjectIdentifier = objectIdentifier;
        Timestamp = timestamp;
        Data = data;
    }

    public LogData(DataType type, string logIdentifier, [CanBeNull] string objectIdentifier, string data, GameObject loggerObject)
    {
        DataType = type;
        LogIdentifier = logIdentifier;
        ObjectIdentifier = string.IsNullOrWhiteSpace(objectIdentifier) ? loggerObject.GetEntityId().ToString() : objectIdentifier;
        Timestamp = DateTime.Now;
        Data = data;
    }

    public override string ToString() => $"[{DataType.ToString()}] [{LogIdentifier}] [{ObjectIdentifier}] [{Timestamp:yyyy-MM-dd_HH-mm-ss-fff}] {Data}";

#if UNITY_EDITOR

    private static bool GetNextArgument(ref string s, out string argument, out string error)
    {
        const string splitter = "] [";

        argument = null;
        error = null;
        
        if (!s.Contains(splitter))
        {
            error = "argument is missing";
            return false;
        }
        
        var nextSplit = s.IndexOf(splitter, StringComparison.Ordinal);
        argument = s[..nextSplit];
        s = s[(nextSplit + 3)..];

        return true;
    }
    
    public static bool FromString(string s, out LogData data, out string error)
    {
        data = null;
        error = null;

        if (!s.StartsWith("["))
        {
            error = "Entry does not start with '['";
            return false;
        }

        s = s[1..];

        // Parsing Datatype
        
        if (!GetNextArgument(ref s, out var argDataType, out var argError))
        {
            error = $"Invalid dataType: {argError}";
            return false;
        }

        if (!Enum.TryParse(argDataType, out DataType dataType))
        {
            error = "Invalid dataType: unknown type";
            return false;
        }
        
        // Parsing LogIdentifier

        if (!GetNextArgument(ref s, out var logIdentifier, out argError))
        {
            error = $"Invalid logIdentifier: {argError}";
            return false;
        }
        
        // Parsing ObjectIdentifier

        if (!GetNextArgument(ref s, out var objectIdentifier, out argError))
        {
            error = $"Invalid objectIdentifier: {argError}";
            return false;
        }

        var args = s.Split("] ");
        var argTimeStamp = args[0];
        var argData = args[1];
        
        if (!DateTime.TryParseExact(
                argTimeStamp,
                "yyyy-MM-dd_HH-mm-ss-fff",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var timestamp))
        {
            error = "Invalid timestamp";
            return false;
        }

        data = new LogData(dataType, logIdentifier, objectIdentifier, timestamp, argData);

        return true;
    }
#endif
}
