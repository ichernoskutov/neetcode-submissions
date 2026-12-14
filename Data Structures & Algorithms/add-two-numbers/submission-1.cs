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
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2) {
        var remainder = 0;
        var dummy = new ListNode();
        var cur = dummy;
        while (l1 != null || l2 != null || remainder > 0)
        {
            var newVal = (l1?.val ?? 0) + (l2?.val ?? 0) + remainder;
            remainder = newVal / 10;
            cur.next = new ListNode(newVal % 10);

            cur = cur.next;
            l1 = l1?.next;
            l2 = l2?.next;
        }

        return dummy.next;
    }
}
