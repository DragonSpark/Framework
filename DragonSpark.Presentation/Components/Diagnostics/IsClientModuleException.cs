using DragonSpark.Application.Diagnostics;
using Microsoft.JSInterop;

namespace DragonSpark.Presentation.Components.Diagnostics;

sealed class IsClientModuleException : ProcessedExceptionCondition
{
	public static IsClientModuleException Default { get; } = new();

	IsClientModuleException()
		: base(x => x is JSException { Message: var message }
		            && ((message.StartsWith("Could not find '", StringComparison.Ordinal)
		                 && message.Contains("was undefined", StringComparison.Ordinal))
		                || message.Contains("dynamically imported module", StringComparison.Ordinal)
		                || message.Contains("module script failed", StringComparison.Ordinal))) {}
}