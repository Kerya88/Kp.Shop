namespace Kp.Shop.Core;

public class OperationResult<T>
{
    public bool Success { get; set; }
    public T? Result { get; set; }
    public string? Message { get; set; }
}