public class Solution {
    public int MaxProfit(int[] prices) {
        var result = 0;
        var min = int.MaxValue;
        for (var i = 0; i < prices.Length; i++)
        {
            result = Math.Max(result, prices[i] - min);
            min = Math.Min(min, prices[i]);
        }

        return result;
    }
}
