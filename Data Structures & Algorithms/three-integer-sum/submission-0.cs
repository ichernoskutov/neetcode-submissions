public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        Array.Sort(nums);
        var result = new List<List<int>>();

        for (var i = 0; i < nums.Length; i++)
        {
            if (i > 0 && nums[i] == nums[i - 1])
                continue;
            var target = -nums[i];
            int left = i + 1, right = nums.Length - 1;
            while (left < right)
            {
                var currentPair = nums[left] + nums[right];
                if (target == currentPair)
                {
                    result.Add([nums[i], nums[left], nums[right]]);
                     left++;
                    right--;

                    while (left < right && nums[left] == nums[left - 1])
                        left++;

                    while (left < right && nums[right] == nums[right + 1])
                        right--;
                }
                else if (target < currentPair)
                {
                    right--;
                }
                else
                {
                    left++;
                }
            }
        }

        return result;
    }
}
