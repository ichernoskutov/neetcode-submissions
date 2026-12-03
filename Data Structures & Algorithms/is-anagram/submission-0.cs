public class Solution {
    public bool IsAnagram(string s, string t) {
        if (string.IsNullOrEmpty(s) || string.IsNullOrEmpty(t))
            return false;

        var chars = new int [256];

        foreach(var c in s){
            chars[c]++;
        }
        
        foreach(var c in t){
            if (--chars[c] < 0)
                return false;
        }

        for (int i = 'a'; i < 'z'; i++){
            if (chars[i] != 0)
                return false;
        }

        return true;
    }
}
