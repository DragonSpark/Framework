using DragonSpark.Model.Selection.Conditions;
using Sentry.Protocol;
using System.Buffers;

namespace DragonSpark.Sentry;

sealed class ContainsIgnoredTypes : ICondition<SentryException>
{
	public static ContainsIgnoredTypes Default { get; } = new();

	ContainsIgnoredTypes() : this(IgnoredExceptionTypes.Default) {}

	readonly SearchValues<string> _types;

	public ContainsIgnoredTypes(SearchValues<string> types) => _types = types;

	public bool Get(SentryException parameter) => parameter.Type is not null && _types.Contains(parameter.Type);
}