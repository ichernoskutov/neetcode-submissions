public class Solution {
    public int Trap(int[] height) {
        var result = 0;
        var stack = new Stack<(int LeftIndex, int RowHeight)>();
        for (var i = 1; i < height.Length; i++)
        {
            if (height[i - 1] > height[i])
            {
                for (var row = height[i - 1]; row > height[i]; row--)
                {
                    stack.Push((i - 1, row));
                }
            }
            if (height[i - 1] < height[i])
            {
                while (stack.Count > 0 && stack.Peek().RowHeight <= height[i])
                {
                    var openRow = stack.Pop();
                    result += i - openRow.LeftIndex - 1;
                }
            }
        }

        return result;
    }
}
