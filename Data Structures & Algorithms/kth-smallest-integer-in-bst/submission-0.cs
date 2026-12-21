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
    public int KthSmallest(TreeNode root, int k) {
        return FindNode(root, ref k)
            ?? throw new ArgumentOutOfRangeException(
                nameof(k), k, "k exceeds the number of nodes in the tree.");
    }

    private int? FindNode(TreeNode root, ref int k)
    {
        if (root == null)
            return null;

        var left = FindNode(root.left, ref k);
        if (left != null)
            return left;

        if (--k == 0)
            return root.val;

        return FindNode(root.right, ref k);
    }
}
