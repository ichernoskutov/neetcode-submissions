public class Solution {
    public int CharacterReplacement(string s, int k) {
        var left = 0;
        var maxFreq = 0;
        var result = 0;
        var dict = new Dictionary<char, int>();

        for (var right = 0; right < s.Length; right++)
        {
            dict[s[right]] = dict.GetValueOrDefault(s[right]) + 1;
            maxFreq = Math.Max(dict[s[right]], maxFreq);
            while ((right - left + 1) - maxFreq > k)
            {
                dict[s[left]]--;
                left++;
            }
             
            result = Math.Max(right - left + 1, result);
        }

        return result;
    }
}
