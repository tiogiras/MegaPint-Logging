using System;
using System.Globalization;
using JetBrains.Annotations;
using UnityEngine;

public class LogData
{
    private readonly string _data;
    private readonly DataType _dataType;
    private readonly string _logIdentifier;
    private readonly string _objectIdentifier;
    private readonly DateTime _timestamp;

    private LogData(DataType type, string logIdentifier, string objectIdentifier, DateTime timestamp, string data)
    {
        _dataType = type;
        _logIdentifier = logIdentifier;
        _objectIdentifier = objectIdentifier;
        _timestamp = timestamp;
        _data = data;
    }

    public LogData(DataType type, string logIdentifier, [CanBeNull] string objectIdentifier, string data, GameObject loggerObject)
    {
        _dataType = type;
        _logIdentifier = logIdentifier;
        _objectIdentifier = string.IsNullOrWhiteSpace(objectIdentifier) ? loggerObject.GetEntityId().ToString() : objectIdentifier;
        _timestamp = DateTime.Now;
        _data = data;
    }

    public override string ToString() => $"[{_dataType.ToString()}] [{_logIdentifier}] [{_objectIdentifier}] [{_timestamp:yyyy-MM-dd_HH-mm-ss-fff}] {_data}";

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
