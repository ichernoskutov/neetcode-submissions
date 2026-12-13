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
    public void ReorderList(ListNode head) {
        var mid = SplitList(head);
        var reversed = ReverseList(mid);
        MergeLists(head, reversed);
    }

    private ListNode SplitList(ListNode head)
    {
        var slow = head;
        var fast = head;

        while (fast != null && fast.next != null)
        {
            slow = slow.next;
            fast = fast.next.next;
        }
        var secondHalf = slow.next;
        slow.next = null;

        return secondHalf;
    }

    private ListNode ReverseList(ListNode head)
    {
        ListNode prevNode = null;

        while (head != null)
        {
            var nextNode = head.next;
            head.next = prevNode;
            prevNode = head;
            head = nextNode;
        }

        return prevNode;
    }

    private void MergeLists(ListNode list1, ListNode list2)
    {
        while (list2 != null)
        {
            var nextList1 = list1.next;
            var nextList2 = list2.next;

            list1.next = list2;
            list2.next = nextList1;

            list1 = nextList1;
            list2 = nextList2;
        }
    }
}
