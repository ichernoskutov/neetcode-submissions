public class Solution {
    public bool SearchMatrix(int[][] matrix, int target) {
        var left = 0;
        var right = matrix.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (matrix[mid][0] <= target)
            {
                left = mid + 1;
            }
            else 
            {
                right = mid;
            }
        }

        if (right == 0) 
            return false; 

        var row = right - 1;
        left = 0;
        right = matrix[row].Length - 1;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (matrix[row][mid] == target)
            {
                return true;
            }
            if (matrix[row][mid] < target)
            {
                left = mid + 1;
            }
            else 
            {
                right = mid - 1;
            }
        }

        return false;
    }
}
