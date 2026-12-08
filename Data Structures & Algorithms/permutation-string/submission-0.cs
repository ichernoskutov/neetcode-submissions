public class Solution {
    public bool CheckInclusion(string s1, string s2) {
        var l = 0;

        var stringMap = new Dictionary<char, int>();
        for (var i = 0; i < s1.Length; i++)
        {
            stringMap[s1[i]] = stringMap.GetValueOrDefault(s1[i]) + 1;
        }

        var windowMap = new Dictionary<char, int>();
        for (var r = 0; r < s2.Length; r++)
        {
            windowMap[s2[r]] = windowMap.GetValueOrDefault(s2[r]) + 1;
            if (r - l + 1 == s1.Length)
            {
                bool areEqual = windowMap.Count == stringMap.Count && 
                windowMap.All(kvp => stringMap.TryGetValue(kvp.Key, out var val) && val == kvp.Value);
                if (areEqual)
                {
                    return true;
                }
                else
                {
                    windowMap[s2[l]]--;
                    if (windowMap[s2[l]] == 0)
                        windowMap.Remove(s2[l]);
                    l++;
                }
            }
        }

        return false;
    }
}
