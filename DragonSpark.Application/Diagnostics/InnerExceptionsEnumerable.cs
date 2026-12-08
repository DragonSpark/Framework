namespace DragonSpark.Application.Diagnostics;

public readonly struct InnerExceptionsEnumerable
{
	readonly Exception _exception;

	public InnerExceptionsEnumerable(Exception exception) => _exception = exception;

	public InnerExceptionsEnumerator GetEnumerator() => new(_exception);
}