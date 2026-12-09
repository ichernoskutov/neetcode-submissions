public class Solution {
    public int EvalRPN(string[] tokens) {
        var stack = new Stack<int>();
        var operators = new HashSet<string> {"*", "-", "+", "/"};
        foreach (var token in tokens)
        {
            if (operators.Contains(token))
            {
                var val2 = stack.Pop();
                var val1 = stack.Pop();

                stack.Push(PerformOperation(val1, val2, token));
            }
            else 
            {
                stack.Push(int.Parse(token));
            }
        }

        return stack.Pop();
    }

    private int PerformOperation(int val1, int val2, string operation) => operation switch 
    {
        "+" => val1 + val2,
        "-" => val1 - val2,
        "*" => val1 * val2,
        "/" => val1 / val2,
        _ => throw new ArgumentException("Unknown operator")
    };
}
