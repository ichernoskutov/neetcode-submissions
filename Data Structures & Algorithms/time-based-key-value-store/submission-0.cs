public class TimeMap
{
    private readonly Dictionary<string, List<TimedValue>> _map = new();
    
    public void Set(string key, string value, int timestamp)
    {
        if (!_map.TryGetValue(key, out var set))
        {
            set = new List<TimedValue>();
            _map[key] = set;
        }

        set.Add(new TimedValue(value, timestamp));
    }
    
    public string Get(string key, int timestamp)
    {
        if (_map.TryGetValue(key, out var value))
        {
            return BinarySearch(value, timestamp);
        }
        else 
            return "";
    }

    private string BinarySearch(List<TimedValue> values, int timestamp)
    {
        var left = 0;
        var right = values.Count - 1;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;
            
            if (values[mid].Timestamp == timestamp)
                return values[mid].Value;

            if (values[mid].Timestamp < timestamp)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right >= 0 ? values[right].Value : "";
    }
}

private record TimedValue(string Value, int Timestamp);