public class Solution {
    public int LongestConsecutive(int[] nums) {
        // var startingPoints = new HasSet<int>();

        // for (var i = 0; i < nums.Length; i++)
        // {
        //     var lesser = nums[i] - 1;
        //     var greater = nums[i] + 1;

        //     if (startingPoints.Contains(lesser))
        //         continue;
        //     if (startingPoints.Contains(greater))
        //     {
        //         startingPoints.Remove(greater);
        //     }

        //     startingPoints.Add(nums[i]);
        // }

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
