public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var counts = new Dictionary<int,int>();

        foreach (var num in nums){
            counts.TryGetValue(num, out var count);
            counts[num] = ++count;
        }

        return counts
            .OrderByDescending(x => x.Value)
            .Take(k)
            .Select(x => x.Key)
            .ToArray();
    }
}
