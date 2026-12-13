using DragonSpark.Model.Selection.Conditions;
using Sentry.Protocol;

namespace DragonSpark.Sentry;

sealed class ShouldIgnoreOther : ICondition<SentryException> // https://github.com/dotnet/aspnetcore/issues/45980
{
	public static ShouldIgnoreOther Default { get; } = new();

	ShouldIgnoreOther() {}

	public bool Get(SentryException parameter)
		=> parameter.Type == typeof(NullReferenceException).FullName
		   && parameter.Stacktrace?.Frames?.Any(f => f.Function?.Contains("EndInvokeDotNetAfterTask",
		                                                                  StringComparison.Ordinal) == true) == true;
}