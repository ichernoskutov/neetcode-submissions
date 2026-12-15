public class LRUCache {
    private int _capacity;
    private Dictionary<int, ListNode> _map;
    private LinkedList _list = new();

    public LRUCache(int capacity) {
        _capacity = capacity;
        _map = new(capacity);
    }
    
    public int Get(int key)
    {
        if (!_map.TryGetValue(key, out var node))
            return -1;

        _list.MoveToTail(node);

        return node.Value;
    }
    
    public void Put(int key, int value)
    {
        if (_map.TryGetValue(key, out var node))
        {
            node.Value = value;
            _list.RemoveNode(node);
        }
        else
        {
            if (_map.Count == _capacity)
            {
                var keyToRemove = _list.MoveHead();
                _map.Remove(keyToRemove);
            }

            node = new ListNode(key, value);
            _map[key] = node;
        }

        _list.InsertTail(node);
    }

    private class ListNode
    {
        public int Key { get; set; }
        public int Value { get; set; }
        public ListNode Prev { get; set; }
        public ListNode Next { get; set; }

        public ListNode(int key, int value)
        {
            Key = key;
            Value = value;
        }
    }

    private class LinkedList 
    {
        private ListNode _head;
        private ListNode _tail;

        public void RemoveNode(ListNode node)
        {
            var prev = node.Prev;
            var next = node.Next;

            if (prev != null)
                prev.Next = next;
            else
                _head = next;

            if (next != null)
                next.Prev = prev;
            else
                _tail = prev;

            node.Prev = null;
            node.Next = null;
        }

        public int MoveHead()
        {
            var key = _head.Key;

            _head = _head.Next;

            if (_head == null)
                _tail = null;
            else 
                _head.Prev = null;

            return key;
        }

        public void InsertTail(ListNode node)
        {
            if (_head == null)
            {
                _head = node;
                _tail = node;
                return;
            }

            var curTail = _tail;
            _tail = node;
            _tail.Prev = curTail;
            curTail.Next = _tail;
        }

        public void MoveToTail(ListNode node)
        {
            if (node == _tail)
                return;

            RemoveNode(node);
            InsertTail(node);
        }
    }
}