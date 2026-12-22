
/// <summary>
/// A class for any HTTP errors.
/// </summary>
public class ApiError
{
    /// <summary>
    /// Gets/sets the status code.
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// Gets/sets the error message.
    /// </summary>
    public string Message { get; set; } = string.Empty;
}
