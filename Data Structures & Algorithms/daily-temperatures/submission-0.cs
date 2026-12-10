public class Solution {
    public int[] DailyTemperatures(int[] temps) {
        var stack = new Stack<(int Index, int Value)>();
        var length = temps.Length;
        var result = new int[length];
        Array.Fill(result, 0);

        for (var i = 0; i < length; i++)
        {
            while (stack.Count > 0 && stack.Peek().Value < temps[i])
            {
                var top = stack.Pop();
                result[top.Index] = i - top.Index;
            }
            stack.Push((i, temps[i]));
        }

        return result;
    }
}
