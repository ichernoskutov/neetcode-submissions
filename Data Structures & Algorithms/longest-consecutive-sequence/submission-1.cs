public class Solution {
    public int LongestConsecutive(int[] nums) {
        var hashSet = nums.ToHashSet();
        var max = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            if (hashSet.Contains(nums[i] - 1))
                continue;
            
            var currentSequence = 1;
            var greater = nums[i] + 1;
            while (hashSet.Contains(greater))
            {
                currentSequence++;
                greater++;
            }

            if (currentSequence > max)
                max = currentSequence;
        }

        return max;
    }
}
