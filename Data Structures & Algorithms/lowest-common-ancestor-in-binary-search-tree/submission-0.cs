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
    public TreeNode LowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q) {
        if (root == p || root == q)
            return root;

        if (root.val > p.val)
        {
            if (root.val > q.val)
                return LowestCommonAncestor(root.left, p, q);
            else 
                return root;
        }
        else
        {
            if (root.val > q.val)
                return root;
            else 
                return LowestCommonAncestor(root.right, p, q);
        }
    }
}
