/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {
    public int DiameterOfBinaryTree(TreeNode root) {
        var result = 0;
        GetDiameter(root, ref result);
        return result;
    }

    private int GetDiameter(TreeNode root, ref int length)
    {
        if (root == null)
            return 0;

        var leftLength = GetDiameter(root.left, ref length);
        var rightLength = GetDiameter(root.right, ref length);

        length = Math.Max(leftLength + rightLength, length);

        return 1 + Math.Max(leftLength, rightLength);
    }
}
