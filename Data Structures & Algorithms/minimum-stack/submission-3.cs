public class MinStack {
    private Stack<int> _mins;
    private Stack<int> _stack;
    public MinStack() {
        _mins = new Stack<int>();
        _stack = new Stack<int>();
    }
    
    public void Push(int val) {
        _stack.Push(val);

        if (_mins.Count == 0 || val <= _mins.Peek())
        {
            _mins.Push(val);
        }
    }
    
    public void Pop() {
        var pop = _stack.Pop();
        if (pop == _mins.Peek())
            _mins.Pop();
    }
    
    public int Top() {
        return _stack.Peek();
    }
    
    public int GetMin() {
        return _mins.Peek();
    }
}
