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
    public int MaxDepth(TreeNode root) {
        return GetDepth(root, 0);
    }

    private int GetDepth(TreeNode root, int depth)
    {
        if (root == null)
            return depth;

        var leftDepth = GetDepth(root.left, depth + 1);
        var rightDepth = GetDepth(root.right, depth + 1);

        return Math.Max(leftDepth, rightDepth);
    }
}
