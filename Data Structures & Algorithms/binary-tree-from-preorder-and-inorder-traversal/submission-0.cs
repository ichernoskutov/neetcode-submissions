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
    public TreeNode BuildTree(int[] preorder, int[] inorder) {
        if (preorder.Length == 0)
            return null;

        var root = new TreeNode(preorder[0]);
        var rootIndex = Array.IndexOf(inorder, root.val);

        root.left = BuildTree(
            preorder[1..(rootIndex + 1)],
            inorder[..rootIndex]
        );

        root.right = BuildTree(
            preorder[(rootIndex + 1)..],
            inorder[(rootIndex + 1)..]
        );

        return root;
    }
}
