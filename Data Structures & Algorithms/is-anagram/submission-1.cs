public class Solution {
    public bool IsAnagram(string s, string t) {
        if (string.IsNullOrEmpty(s) || string.IsNullOrEmpty(t))
            return false;

        if (s.Length != t.Length)
            return false;

        var chars = new int [26];

        foreach(var c in s){
            chars[c - 'a']++;
        }
        
        foreach(var c in t){
            if (--chars[c-'a'] < 0)
                return false;
        }

        return true;
    }
}
