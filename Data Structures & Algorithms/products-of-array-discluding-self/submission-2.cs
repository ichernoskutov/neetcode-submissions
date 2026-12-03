public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        var res = new int[nums.Length];

        res[0] = 1;
        res[nums.Length - 1] = 1;

        for (var i = 1; i < nums.Length; i++)
            res[i] = res[i - 1] * nums[i -1 ];

        var product = 1;
        for (var i = nums.Length - 2; i >= 0; i--){
            product *= nums[i + 1];
            res[i] *= product;
        }

        return res;
    }
}
