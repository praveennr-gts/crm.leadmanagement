namespace Gabriels.CRM.Shared.Results;

/// <summary>Railway-oriented result that replaces ProcessResult&lt;T&gt; from the legacy Common project.</summary>
public sealed class Result<T>
{
    private readonly T? _value;
    private readonly string? _error;

    private Result(T value) { _value = value; IsSuccess = true; }
    private Result(string error) { _error = error; IsSuccess = false; }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;

    public T Value => IsSuccess ? _value! : throw new InvalidOperationException("Cannot access Value on a failed result.");
    public string Error => IsFailure ? _error! : throw new InvalidOperationException("Cannot access Error on a successful result.");

    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failure(string error) => new(error);

    public Result<TOut> Map<TOut>(Func<T, TOut> mapper) =>
        IsSuccess ? Result<TOut>.Success(mapper(_value!)) : Result<TOut>.Failure(_error!);

    public async Task<Result<TOut>> MapAsync<TOut>(Func<T, Task<TOut>> mapper) =>
        IsSuccess ? Result<TOut>.Success(await mapper(_value!)) : Result<TOut>.Failure(_error!);

    public override string ToString() => IsSuccess ? $"Success({_value})" : $"Failure({_error})";
}

/// <summary>Unit result (no return value) — for commands that only succeed or fail.</summary>
public sealed class Result
{
    private readonly string? _error;

    private Result() { IsSuccess = true; }
    private Result(string error) { _error = error; IsSuccess = false; }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string Error => IsFailure ? _error! : throw new InvalidOperationException("Cannot access Error on a successful result.");

    public static Result Success() => new();
    public static Result Failure(string error) => new(error);
    public static Result<T> Success<T>(T value) => Result<T>.Success(value);
    public static Result<T> Failure<T>(string error) => Result<T>.Failure(error);

    public override string ToString() => IsSuccess ? "Success" : $"Failure({_error})";
}
