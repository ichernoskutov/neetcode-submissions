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
        var indices = new Dictionary<int, int>(inorder.Length);

        for (int i = 0; i < inorder.Length; i++)
            indices[inorder[i]] = i;

        return Build(preorder.AsSpan(), 0);

        TreeNode Build(ReadOnlySpan<int> preorder, int inorderStart) {
            if (preorder.IsEmpty)
                return null;

            var root = new TreeNode(preorder[0]);
            var rootIndex = indices[root.val];
            var leftSize = rootIndex - inorderStart;

            root.left = Build(
                preorder[1..(leftSize + 1)],
                inorderStart
            );

            root.right = Build(
                preorder[(leftSize + 1)..],
                rootIndex + 1
            );

            return root;
        }
    }
}
