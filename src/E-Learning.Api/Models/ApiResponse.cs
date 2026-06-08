using System.Text.Json.Serialization;

namespace E_Learning.Api.Models;

public class ApiResponse
{
    public bool Success { get; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public object? Data { get; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Code { get; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Message { get; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public object? Errors { get; }

    private ApiResponse(bool success, object? data, string? code, string? message, object? errors)
    {
        Success = success;
        Data = data;
        Code = code;
        Message = message;
        Errors = errors;
    }

    public static ApiResponse SuccessResponse(object? data = null)
    {
        return new ApiResponse(true, data ?? new object(), null, null, null);
    }

    public static ApiResponse FailureResponse(string code, string message, object? errors = null)
    {
        return new ApiResponse(false, null, code, message, errors);
    }
}
