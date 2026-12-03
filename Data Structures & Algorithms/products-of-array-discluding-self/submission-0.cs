public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        var prefixes = new int[nums.Length];
        var suffixes = new int[nums.Length];
        var product = 1;

        prefixes[0] = 1;
        suffixes[0] = 1;
        prefixes[nums.Length - 1] = 1;
        suffixes[nums.Length - 1] = 1;

        for (var i = 1; i < nums.Length; i++){
            product *= nums[i - 1];
            prefixes[i] = product;
        }

        product = 1;
        for (var i = nums.Length - 2; i >= 0; i--){
            product *= nums[i + 1];
            suffixes[i] = product;
        }

        var res = new int[nums.Length];
        for (var i = 0; i < nums.Length; i++){
            res[i] = prefixes[i] * suffixes[i];
        }

        return res;
    }
}
