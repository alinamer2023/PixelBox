namespace PixelBox.Services;

public interface ICommandHistoryManager
{
    bool CanUndo { get; }
    bool CanRedo { get; }
    event Action? OnHistoryChanged;

    Task RegisterSnapshotAsync(string snapshotDataUrl);
    Task<string?> UndoAsync();
    Task<string?> RedoAsync();
    void Clear();
}

public class CommandHistoryManager : ICommandHistoryManager
{
    private readonly Stack<string> _undoStack = new();
    private readonly Stack<string> _redoStack = new();
    private const int MaxHistory = 30;

    public bool CanUndo => _undoStack.Count > 1;
    public bool CanRedo => _redoStack.Count > 0;
    public event Action? OnHistoryChanged;

    public Task RegisterSnapshotAsync(string snapshotDataUrl)
    {
        if (string.IsNullOrEmpty(snapshotDataUrl)) return Task.CompletedTask;

        _undoStack.Push(snapshotDataUrl);
        _redoStack.Clear();

        if (_undoStack.Count > MaxHistory)
        {
            var items = _undoStack.ToArray();
            _undoStack.Clear();
            for (int i = MaxHistory - 1; i >= 0; i--)
            {
                _undoStack.Push(items[i]);
            }
        }

        OnHistoryChanged?.Invoke();
        return Task.CompletedTask;
    }

    public Task<string?> UndoAsync()
    {
        if (!CanUndo) return Task.FromResult<string?>(null);

        var current = _undoStack.Pop();
        _redoStack.Push(current);
        var previous = _undoStack.Peek();

        OnHistoryChanged?.Invoke();
        return Task.FromResult<string?>(previous);
    }

    public Task<string?> RedoAsync()
    {
        if (!CanRedo) return Task.FromResult<string?>(null);

        var next = _redoStack.Pop();
        _undoStack.Push(next);

        OnHistoryChanged?.Invoke();
        return Task.FromResult<string?>(next);
    }

    public void Clear()
    {
        _undoStack.Clear();
        _redoStack.Clear();
        OnHistoryChanged?.Invoke();
    }
}
