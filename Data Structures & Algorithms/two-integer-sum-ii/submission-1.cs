public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        int left = 0, right = numbers.Length - 1;
        while (left < right)
        {
            var currentPair = numbers[left] + numbers[right];
            if (currentPair == target)
            {
                return [left + 1, right + 1];
            }
            if (currentPair > target)
            {
                right--;
            }
            else
            {
                left++;
            }
        }

        throw new ArgumentException("Invalid input");
    }
}
