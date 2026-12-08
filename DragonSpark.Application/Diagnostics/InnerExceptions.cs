using DragonSpark.Model.Selection;

namespace DragonSpark.Application.Diagnostics;

sealed class InnerExceptions : ISelect<Exception, InnerExceptionsEnumerable>
{
	public static InnerExceptions Default { get; } = new();

	InnerExceptions() {}

	public InnerExceptionsEnumerable Get(Exception parameter) => new(parameter);
}