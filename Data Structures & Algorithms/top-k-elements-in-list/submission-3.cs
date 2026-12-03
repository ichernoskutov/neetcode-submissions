public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var counts = new Dictionary<int,int>();
        
        var maxFrequency = 0;
        foreach (var num in nums){
            counts.TryGetValue(num, out var count);
            counts[num] = ++count;
            if (count > maxFrequency)
                maxFrequency = count;
        }

        var freqs = new List<int>[maxFrequency + 1];

        foreach (var count in counts){
            (freqs[count.Value] ??= []).Add(count.Key);
        }

        var res = new int[k];
        var index = 0;
        for (var i = freqs.Length - 1; i > 0 && index < k; i--){
            if (freqs[i] is null){
                continue;
            }

            foreach (var freq in freqs[i]){
                res[index++] = freq;
                if (index == k)
                    return res;
            }
        }

        return res;
    }
}
