using System;
using JetBrains.Annotations;
using UnityEngine;

public class LogData
{
    private readonly string _data;
    private readonly DataType _dataType;
    private readonly string _logIdentifier;
    private readonly string _objectIdentifier;
    private readonly DateTime _timestamp;
    
    public LogData(DataType type, string logIdentifier, [CanBeNull] string objectIdentifier, string data, GameObject loggerObject)
    {
        _dataType = type;
        _logIdentifier = logIdentifier;
        _objectIdentifier = string.IsNullOrWhiteSpace(objectIdentifier) ? loggerObject.GetInstanceID().ToString() : objectIdentifier;
        _timestamp = DateTime.Now;
        _data = data;
    }

    public override string ToString() => $"[{_dataType.ToString()}] [{_logIdentifier}] [{_objectIdentifier}] [{_timestamp:yyyy-MM-dd_HH-mm-ss-fff}] {_data}";
}
