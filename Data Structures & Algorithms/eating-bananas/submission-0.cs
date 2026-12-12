public class Solution {
    public int MinEatingSpeed(int[] piles, int h) {
        var max = piles.Max();
        var left = 1;
        var right = max + 1;
        while(left < right)
        {
            var mid = left + (right - left) / 2;
            var hours = GetHoursToComplete(piles, mid);
            if (hours > h)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }

    private int GetHoursToComplete(int[] piles, int rate)
    {
        var result = 0;
        for (var i = 0; i < piles.Length; i++)
        {
            result += (int)Math.Ceiling((double)piles[i] / rate);
        }
        return result;
    }
}
