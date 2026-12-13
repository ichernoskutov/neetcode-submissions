/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */

public class Solution {
    public bool HasCycle(ListNode head) {
        var turtle = head;
        if (head == null || head.next == null)
            return false;
        var rabbit = head.next;
        
        while (rabbit != turtle && turtle != null && rabbit != null)
        {
            turtle = turtle.next;
            rabbit = rabbit.next;
            if (rabbit != null)
                rabbit = rabbit.next;
        }

        return rabbit != null && turtle != null;
    }
}
