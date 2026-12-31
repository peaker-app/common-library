namespace Common.Domain.Results;

public sealed record ThrottledError(string Code, string Description, TimeSpan RetryAfter)
    : Error(Code, Description, ErrorType.TooManyRequests);
