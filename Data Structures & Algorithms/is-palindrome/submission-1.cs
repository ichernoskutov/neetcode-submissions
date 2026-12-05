public class Solution {

    private bool IsAphaNumeric(char c)
    {
        return (c >= 'a' && c <= 'z')
        || (c >= 'A' && c <= 'Z')
        || (c >= '0' && c <= '9');
    }

    public bool IsPalindrome(string s) {
        for (int left = 0, right = s.Length - 1; left < right; left++, right--)
        {
            while (!IsAphaNumeric(s[left]) && left < right)
            {
                left++;
            }
            while (!IsAphaNumeric(s[right]) && left < right)
            {
                right--;
            }

            if (char.ToUpperInvariant(s[left]) != char.ToUpperInvariant(s[right]))
                return false;
        }
        return true;
    }
}
