public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var counts = new Dictionary<int,int>();

        foreach (var num in nums){
            counts.TryGetValue(num, out var count);
            counts[num] = ++count;
        }

        var heap = new PriorityQueue<int, int>();
        foreach (var count in counts){
            heap.Enqueue(count.Key, count.Value);
            if (heap.Count > k)
                heap.Dequeue();
        }

        var res = new int[k];
        for (var i = 0; i < k; i++){
            res[i] = heap.Dequeue();
        }

        return res;
    }
}
