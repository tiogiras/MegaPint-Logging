using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace MegaPint.Editor.Scripts.Internal
{
    public class ParsedLogfile
    {
        public LogData[] Entries { get; }
        
        public DateTime StartTime { get; private set; }
        public DateTime EndTime { get; private set; }
        public TimeSpan Duration {get; private set;}

        public readonly Dictionary<DataType, Dictionary<string, Dictionary<string, List<LogData>>>> EntriesSorted = new();
        
        public DataType[] GetUsedDataTypes() => EntriesSorted.Keys.ToArray();
        
        public string[] EventIdentifiers { get; private set; }

        public int GetAmount() => Entries.Length;

        public LogData[] GetEntries(DataType dataType)
        {
            var entries = new List<LogData>();

            if (!EntriesSorted.TryGetValue(dataType, out var sortedEntries))
                return entries.ToArray();
            
            foreach (var (_, value) in sortedEntries)
            {
                foreach (var kvp in value)
                {
                    entries.AddRange(kvp.Value);
                }
            }

            return entries.ToArray();
        }

        public LogData[] GetEntries(DataType dataType, string logIdentifier)
        {
            var entries = new List<LogData>();
            
            if (!EntriesSorted.TryGetValue(dataType, out var topLevel))
                return entries.ToArray();
            
            if (!topLevel.TryGetValue(logIdentifier, out var sortedEntries))
                return entries.ToArray();
            
            foreach (var (_, value) in sortedEntries)
            {
                entries.AddRange(value);
            }

            return entries.ToArray();
        }
        
        public LogData[] GetEntries(DataType dataType, string logIdentifier, string objectIdentifier)
        {
            var entries = new List<LogData>();
            
            if (!EntriesSorted.TryGetValue(dataType, out var topLevel))
                return entries.ToArray();
            
            if (!topLevel.TryGetValue(logIdentifier, out var sortedEntries))
                return entries.ToArray();

            sortedEntries.TryGetValue(objectIdentifier, out entries);

            return entries?.ToArray();
        }
        
        public int GetAmount(DataType dataType) => GetEntries(dataType).Length;

        public int GetAmount(DataType dataType, string logIdentifier) => GetEntries(dataType, logIdentifier).Length;
        
        public ParsedLogfile(LogData[] entries)
        {
            Entries = entries;
        }

        public async Task<(bool, string)> Calculate()
        {
            var (success, error) = await Task.Run(CalculateDuration);

            if (!success) 
                return (false, error);

            (success, error) = await Task.Run(SortEntries);
            
            if (!success) 
                return (false, error);
            
            await Task.Run(CollectEventIdentifiers);
            
            Debug.Log($"Start: {StartTime}");
            Debug.Log($"End: {EndTime}");
            Debug.Log($"Duration: {Duration}");
            
            return (true, null);
        }

        private void CollectEventIdentifiers()
        {
            var events = EntriesSorted[DataType.Event];
            EventIdentifiers = events.Keys.ToArray();
        }

        private (bool, string) SortEntries()
        {
            try
            {
                foreach (var entry in Entries)
                {
                    EntriesSorted.TryAdd(entry.DataType, new Dictionary<string, Dictionary<string, List<LogData>>>());
                    EntriesSorted[entry.DataType].TryAdd(entry.LogIdentifier, new Dictionary<string, List<LogData>>());
                    EntriesSorted[entry.DataType][entry.LogIdentifier].TryAdd(entry.ObjectIdentifier, new List<LogData>());
                    EntriesSorted[entry.DataType][entry.LogIdentifier][entry.ObjectIdentifier].Add(entry);
                }
            }
            catch (Exception e)
            {
                return (false, e.Message);
            }
            
            return (true, null);
        }

        private (bool, string) CalculateDuration()
        {
            try
            {
                if (Entries.Length == 0)
                    return (false, "Logfile contains no entries");

                StartTime = Entries[0].Timestamp;
                EndTime = Entries[0].Timestamp;

                for (var i = 1; i < Entries.Length; i++)
                {
                    var timestamp = Entries[i].Timestamp;
                    
                    if (timestamp < StartTime)
                        StartTime = timestamp;
                    
                    if (timestamp > EndTime)
                        EndTime = timestamp;
                }
                
                Duration = EndTime - StartTime;
            }
            catch (Exception e)
            {
                return (false, e.Message);
            }

            return (true, null);
        }
    }
}