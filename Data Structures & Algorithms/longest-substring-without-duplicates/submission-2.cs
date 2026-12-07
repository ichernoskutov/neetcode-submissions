public class Solution {
    public int LengthOfLongestSubstring(string s) {
        var uniqueChars = new HashSet<char>();
        var maxLength = 0;
        var currentLength = 0;
        int left = 0, right = 0;

        while (right < s.Length)
        {
            if (uniqueChars.Contains(s[right]))
            {
                maxLength = Math.Max(right - left, maxLength);
                while (s[left] != s[right])
                {
                    uniqueChars.Remove(s[left]);
                    left++;
                }
                left++;
            }
            {
                uniqueChars.Add(s[right]);
            }

            right++;
            currentLength = right - left;
        }
        
        return Math.Max(currentLength, maxLength);
    }
}
