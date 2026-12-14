/*
// Definition for a Node.
public class Node {
    public int val;
    public Node next;
    public Node random;
    
    public Node(int _val) {
        val = _val;
        next = null;
        random = null;
    }
}
*/

public class Solution {
    public Node copyRandomList(Node head) {
        var nodesMap = new Dictionary<Node, Node>();
        var newHead = new Node(0);
        var newNode = newHead;
        var node = head;
        while (node != null)
        {
            var copied = new Node(node.val);
            nodesMap[node] = copied;
            newNode.next = copied;
            newNode = newNode.next;
            node = node.next;
        }

        node = head;
        newNode = newHead.next;
        while (node != null)
        {
            var randomPointer = node.random != null ? nodesMap[node.random] : null;
            newNode.random = randomPointer;
            node = node.next;
            newNode = newNode.next;
        }

        return newHead.next;
    }
}
