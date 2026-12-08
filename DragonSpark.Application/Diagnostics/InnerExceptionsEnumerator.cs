namespace DragonSpark.Application.Diagnostics;

public struct InnerExceptionsEnumerator
{
	Exception? _current;

	public InnerExceptionsEnumerator(Exception exception) => _current = exception;

	public Exception Current => _current ?? throw new InvalidOperationException();

	public bool MoveNext()
	{
		if (_current is not null)
		{
			_current = _current.InnerException;
			return _current is not null;
		}

		return false;
	}
}