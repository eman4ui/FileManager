namespace FileManager.Models;

public enum OperationStatus
{
    Waiting,
    Running,
    Completed,
    Failed
}

public class OperationInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public OperationStatus Status { get; set; } = OperationStatus.Waiting;
    public int Progress { get; set; }
    public string Message { get; set; } = "";
}