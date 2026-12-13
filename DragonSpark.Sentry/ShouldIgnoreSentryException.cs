using DragonSpark.Model.Selection.Conditions;
using Sentry.Protocol;

namespace DragonSpark.Sentry;

sealed class ShouldIgnoreSentryException : AnyCondition<SentryException>
{
	public static ShouldIgnoreSentryException Default { get; } = new();

	ShouldIgnoreSentryException() : base(ContainsIgnoredTypes.Default, ShouldIgnoreOther.Default) {}
}