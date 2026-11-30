using FileManager.Models;
using System;
using System.Collections.Generic;
using System.Text;


namespace FileManager.Services;

public class OperationManager
{
    
    private readonly object _lock = new object();
    private readonly List<OperationInfo> _operations = new List<OperationInfo>();

    private int _nextId = 1;

    public event Action? Changed;

    public int Create(string name)
    {
        int id;
        lock (_lock)
        {
            id = _nextId;
            _nextId = _nextId + 1;

            OperationInfo op = new OperationInfo();
            op.Id = id;
            op.Name = name;
            op.Status = OperationStatus.Waiting;
            _operations.Add(op);
        }
        NotifyChanged();
        return id;
    }

    public void Start(int id)
    {
        lock (_lock)
        {
            OperationInfo? op = FindById(id);
            if (op != null)
            {
                op.Status = OperationStatus.Running;
                op.Progress = 0;
            }
        }
        NotifyChanged();
    }

    public void Report(int id, int percent)
    {
        if (percent < 0) percent = 0;
        if (percent > 100) percent = 100;

        lock (_lock)
        {
            OperationInfo? op = FindById(id);
            if (op != null)
            {
                op.Progress = percent;
            }
        }
        NotifyChanged();
    }

    public void Complete(int id)
    {
        lock (_lock)
        {
            OperationInfo? op = FindById(id);
            if (op != null)
            {
                op.Status = OperationStatus.Completed;
                op.Progress = 100;
            }
        }
        NotifyChanged();
    }

    public void Fail(int id, string error)
    {
        lock (_lock)
        {
            OperationInfo? op = FindById(id);
            if (op != null)
            {
                op.Status = OperationStatus.Failed;
                op.Message = error;
            }
        }
        NotifyChanged();
    }

    public int CountByStatus(OperationStatus status)
    {
        int count = 0;
        lock (_lock)
        {
            foreach (OperationInfo op in _operations)
            {
                if (op.Status == status)
                {
                    count = count + 1;
                }
            }
        }
        return count;
    }

    public int TotalCount()
    {
        lock (_lock)
        {
            return _operations.Count;
        }
    }

    public List<OperationInfo> GetCopy()
    {
        List<OperationInfo> copy = new List<OperationInfo>();
        lock (_lock)
        {
            foreach (OperationInfo op in _operations)
            {
                OperationInfo item = new OperationInfo();
                item.Id = op.Id;
                item.Name = op.Name;
                item.Status = op.Status;
                item.Progress = op.Progress;
                item.Message = op.Message;
                copy.Add(item);
            }
        }
        return copy;
    }

    private OperationInfo? FindById(int id)
    {
        foreach (OperationInfo op in _operations)
        {
            if (op.Id == id)
            {
                return op;
            }
        }
        return null;
    }

    private void NotifyChanged()
    {
        if (Changed != null)
        {
            Changed();
        }
    }
}