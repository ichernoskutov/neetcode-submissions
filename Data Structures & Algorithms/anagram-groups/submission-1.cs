public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var groups = new Dictionary<string, List<string>>();

        foreach (var str in strs){
            var freqString = GetFreqsString(str);

            if (groups.TryGetValue(freqString, out var group))
                group.Add(str);
            else
                groups[freqString] = [str];
        }

        return groups.Select(x => x.Value).ToList();
    }

    private string GetFreqsString(string s)
    {
        var freqs = new int[26];

        foreach (var c in s){
            freqs[c - 'a']++;
        }

        return string.Join(",", freqs);
    }
}
