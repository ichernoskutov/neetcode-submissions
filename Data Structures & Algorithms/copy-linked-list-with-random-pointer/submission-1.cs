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
        if (head == null)
            return null;

        var cur = head;
        while (cur != null)
        {
            var copy = new Node(cur.val);
            copy.next = cur.next;
            cur.next = copy;
            cur = copy.next;
        }

        cur = head;
        while (cur != null)
        {
            var copy = cur.next;
            copy.random = cur.random?.next;
            cur = copy.next;
        }

        var newHead = head.next;
        cur = newHead;
        while (head != null)
        {
            head.next = cur.next;
            cur.next = cur.next?.next;

            cur = cur.next;
            head = head.next;
        }

        return newHead;
    }
}
