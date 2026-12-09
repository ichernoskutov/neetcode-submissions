public class MinStack {
    private long _min;
    private Stack<long> _stack;
    public MinStack() {
        _stack = new Stack<long>();
    }
    
    public void Push(int val) {
        if (_stack.Count == 0) {
            _stack.Push(0L);
            _min = val;
        } else {
            _stack.Push(val - _min);
            if (val < _min) _min = val;
        }
    }
    
    public void Pop() {
        var pop = _stack.Pop();
        if (pop < 0)
        {
            _min -= pop;
        }
    }
    
    public int Top() {
        long top = _stack.Peek();
        return top > 0 ? (int)(top + _min) : (int)(_min);
    }
    
    public int GetMin() {
        return (int)_min;
    }
}
