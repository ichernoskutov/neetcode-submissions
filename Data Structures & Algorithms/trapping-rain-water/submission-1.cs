public class Solution {
    public int Trap(int[] height) {
        var result = 0;
        var stack = new Stack<(int LeftIndex, int BottomRow, int TopRow)>();
        for (var i = 1; i < height.Length; i++)
        {
            if (height[i - 1] > height[i])
            {
                if (height[i - 1] > height[i])
                {
                    stack.Push((i - 1, height[i] + 1, height[i - 1]));
                }
            }
            else if (height[i - 1] < height[i])
            {
                while (stack.Count > 0 && stack.Peek().BottomRow <= height[i])
                {
                    var range = stack.Pop();
                    int lastClosedRow = Math.Min(height[i], range.TopRow);
                    int rowsClosed = lastClosedRow - range.BottomRow + 1;
                    int width = i - range.LeftIndex - 1;

                    result += rowsClosed * width;

                    if (lastClosedRow < range.TopRow)
                    {
                        stack.Push((range.LeftIndex, lastClosedRow + 1, range.TopRow));
                        break;
                    }
                }
            }
        }

        return result;
    }
}
