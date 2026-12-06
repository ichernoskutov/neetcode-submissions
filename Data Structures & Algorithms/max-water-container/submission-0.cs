public class Solution {
    public int MaxArea(int[] heights) {
        int left = 0, right = heights.Length - 1;
        var max = 0;
        while (left < right)
        {
            var minHeight = Math.Min(heights[left], heights[right]);
            var width = right - left;
            var volume = minHeight * width;
            max = Math.Max(max, volume);

            if (heights[left] > heights[right])
            {
                right--;
            }
            else if (heights[left] < heights[right])
            {
                left++;
            }
            else
            {
                right--;
                left++;
            }
        }

        return max;
    }
}
