public class Solution {
    public bool IsValid(string s) {
        var stack = new Stack<char>();
        var map = new Dictionary<char, char> {
            {'(', ')'},
            {'[', ']'},
            {'{', '}'},
        };

        foreach (var c in s)
        {
            if (c is '[' or '(' or '{')
            {
                stack.Push(c);
            }
            else if (stack.Count == 0)
            {
                return false;
            }
            else
            {
                var lastOpen = stack.Pop();
                if (c != map[lastOpen])
                    return false;
            }
        }

        return stack.Count == 0;
    }
}
