using System;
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
        

        public ParsedLogfile(LogData[] entries)
        {
            Entries = entries;
        }

        public async Task<(bool, string)> Calculate()
        {
            var (success, error) = await Task.Run(CalculateDuration);

            if (!success) 
                return (false, error);
            
            Debug.Log($"Start: {StartTime}");
            Debug.Log($"End: {EndTime}");
            Debug.Log($"Duration: {Duration}");
            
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