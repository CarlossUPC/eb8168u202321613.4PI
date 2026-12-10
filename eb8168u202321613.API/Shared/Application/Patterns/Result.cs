namespace FirstStudent.API.Shared.Application.Patterns;

/// <summary>Represents an operation outcome.</summary>
/// <typeparam name="TValue">Success value type.</typeparam>
/// <typeparam name="TError">Error type.</typeparam>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public abstract record Result<TValue, TError>
{
    /// <summary>Successful outcome.</summary>
    /// <param name="Value">Result value.</param>
    public sealed record Success(TValue Value)
        : Result<TValue, TError>;

    /// <summary>Failed outcome.</summary>
    /// <param name="Error">Operation error.</param>
    public sealed record Failure(TError Error)
        : Result<TValue, TError>;

    /// <summary>Indicates success.</summary>
    public bool IsSuccess => this is Success;

    /// <summary>Indicates failure.</summary>
    public bool IsFailure => this is Failure;

    /// <summary>Transforms a successful value.</summary>
    /// <typeparam name="TNext">New value type.</typeparam>
    /// <param name="onSuccess">Value transformation.</param>
    /// <returns>The transformed outcome.</returns>
    public Result<TNext, TError> Map<TNext>(
        Func<TValue, TNext> onSuccess) =>
        this switch
        {
            Success s =>
                new Result<TNext, TError>.Success(onSuccess(s.Value)),
            Failure f =>
                new Result<TNext, TError>.Failure(f.Error),
            _ => throw new InvalidOperationException(
                "Unknown result type.")
        };

    /// <summary>Transforms either outcome into a result.</summary>
    /// <typeparam name="TResult">Return type.</typeparam>
    /// <param name="onSuccess">Success transformation.</param>
    /// <param name="onFailure">Failure transformation.</param>
    /// <returns>The transformed result.</returns>
    public TResult Fold<TResult>(
        Func<TValue, TResult> onSuccess,
        Func<TError, TResult> onFailure) =>
        this switch
        {
            Success s => onSuccess(s.Value),
            Failure f => onFailure(f.Error),
            _ => throw new InvalidOperationException(
                "Unknown result type.")
        };

    /// <summary>Executes the corresponding outcome action.</summary>
    /// <param name="onSuccess">Success action.</param>
    /// <param name="onFailure">Failure action.</param>
    public void Match(
        Action<TValue> onSuccess,
        Action<TError> onFailure)
    {
        if (this is Success s) onSuccess(s.Value);
        else if (this is Failure f) onFailure(f.Error);
    }
}