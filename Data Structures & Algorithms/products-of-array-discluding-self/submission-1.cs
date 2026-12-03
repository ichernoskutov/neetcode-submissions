public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        var prefixes = new int[nums.Length];
        var suffixes = new int[nums.Length];

        prefixes[0] = 1;
        suffixes[nums.Length - 1] = 1;

        for (var i = 1; i < nums.Length; i++)
            prefixes[i] = prefixes[i - 1] * nums[i -1 ];

        for (var i = nums.Length - 2; i >= 0; i--){
            suffixes[i] = suffixes[i + 1] * nums[i + 1];
        }

        var res = new int[nums.Length];
        for (var i = 0; i < nums.Length; i++){
            res[i] = prefixes[i] * suffixes[i];
        }

        return res;
    }
}
