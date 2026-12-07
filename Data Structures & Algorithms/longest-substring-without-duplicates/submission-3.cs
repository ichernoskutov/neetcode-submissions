public class Solution {
    public int LengthOfLongestSubstring(string s) {
        var uniqueChars = new HashSet<char>();
        var maxLength = 0;
        int left = 0, right = 0;

        while (right < s.Length)
        {
            while (uniqueChars.Contains(s[right]))
            {
                uniqueChars.Remove(s[left]);
                left++;
            }

            uniqueChars.Add(s[right]);
            right++;
            maxLength = Math.Max(right - left, maxLength);
        }
        
        return maxLength;
    }
}
