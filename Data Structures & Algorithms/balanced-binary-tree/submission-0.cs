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
    public bool IsBalanced(TreeNode root)
        => CheckSubtrees(root).IsBalanced;

    private (bool IsBalanced, int Height) CheckSubtrees(TreeNode root)
    {
        if (root == null)
            return (true, 0);

        var left = CheckSubtrees(root.left);

        if (!left.IsBalanced) 
            return (false, 0);
        
        var right = CheckSubtrees(root.right);

        if (!right.IsBalanced) 
            return (false, 0);

        var diff = Math.Abs(right.Height - left.Height);
        return (diff <= 1, Math.Max(right.Height, left.Height) + 1);
    }
}
