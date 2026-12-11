using DragonSpark.Compose;
using DragonSpark.Model.Operations.Selection.Conditions;
using DragonSpark.Model.Selection.Conditions;
using DragonSpark.Model.Sequences;
using DragonSpark.Presentation.Environment;

namespace DragonSpark.Presentation.Components.Diagnostics;

sealed class ShouldReportClientModuleException : IDepending<Exception>
{
	readonly ICondition<Exception> _condition;
	readonly IClientLibrariesReady _ready;
	readonly Array<string>         _libraries;

	public ShouldReportClientModuleException(IClientLibrariesReady ready, Array<string> libraries)
		: this(IsClientModuleException.Default, ready, libraries) {}

	public ShouldReportClientModuleException(ICondition<Exception> condition, IClientLibrariesReady ready,
	                                         Array<string> libraries)
	{
		_condition = condition;
		_ready     = ready;
		_libraries = libraries;
	}

	public async ValueTask<bool> Get(Exception parameter)
	{
		if (_condition.Get(parameter))
		{
			using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(3));
			var       ready   = await _ready.Off(new(_libraries, timeout.Token));
			return ready;
		}

		return true;
	}
}