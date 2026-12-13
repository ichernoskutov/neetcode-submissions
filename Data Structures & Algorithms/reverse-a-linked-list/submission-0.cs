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
    public ListNode ReverseList(ListNode head) {
        ListNode prevElem = null;
        while (head is not null)
        {
            var nextNode = head.next;
            head.next = prevElem;
            prevElem = head;
            head = nextNode;
        }

        return prevElem;
    }
}
