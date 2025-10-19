
namespace UniversityApp.Domain;

public class OperationResult
{
    public string Message { get; set; } = string.Empty;
    public bool Success { get; set; }
    public dynamic? Data { get; set; }

    public static OperationResult Ok(dynamic? data = null, string message = "Operación realizada")
        => new OperationResult { Success = true, Message = message, Data = data };

    public static OperationResult Fail(string message)
        => new OperationResult { Success = false, Message = message, Data = null };
}
  