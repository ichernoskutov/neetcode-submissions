public class Solution {
    public int LongestConsecutive(int[] nums) {
        var hashSet = nums.ToHashSet();
        var max = 0;

        foreach(var num in hashSet)
        {
            if (hashSet.Contains(num - 1))
                continue;
            
            var currentSequence = 1;
            var greater = num + 1;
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
