public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var visited = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++){
            var difference = target - nums[i];
            if (visited.TryGetValue(difference, out var index))
            {
                return [index, i];
            }
            else
                visited[nums[i]] = i;
        }

        throw new ArgumentException("Array does nat contain a valid pair");
    }
}
