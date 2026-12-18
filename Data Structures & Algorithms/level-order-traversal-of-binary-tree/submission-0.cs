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
    public List<List<int>> LevelOrder(TreeNode root) {
        if (root == null)
            return [];

        var queue = new Queue<(TreeNode Node, int Level)>();
        var dict = new Dictionary<int, List<int>>();
        
        queue.Enqueue((root, 0));

        while (queue.Count > 0)
        {
            var (node, level) = queue.Dequeue();
            if (dict.TryGetValue(level, out var list))
                list.Add(node.val);
            else
                dict[level] = [node.val];

            if (node.left != null)
                queue.Enqueue((node.left, level + 1));
            if (node.right != null)
                queue.Enqueue((node.right, level + 1));
        }

        return dict.Values.ToList();
    }
}
