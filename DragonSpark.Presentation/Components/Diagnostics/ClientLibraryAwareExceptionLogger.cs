using DragonSpark.Application.Diagnostics;
using DragonSpark.Compose;
using DragonSpark.Model.Operations.Selection.Conditions;
using DragonSpark.Model.Sequences;
using DragonSpark.Presentation.Environment;

namespace DragonSpark.Presentation.Components.Diagnostics;

sealed class ClientLibraryAwareExceptionLogger : IExceptionLogger
{
	readonly IExceptionLogger      _previous;
	readonly IDepending<Exception> _report;

	public ClientLibraryAwareExceptionLogger(IExceptionLogger previous, IClientLibrariesReady ready,
	                                         Array<string> libraries)
		: this(previous, new ShouldReportClientModuleException(ready, libraries)) {}

	public ClientLibraryAwareExceptionLogger(IExceptionLogger previous, IDepending<Exception> report)
	{
		_previous = previous;
		_report   = report;
	}

	public async ValueTask<Exception> Get(ExceptionInput parameter)
	{
		var (_, exception) = parameter;
		var report = await _report.Off(exception);
		return report ? await _previous.Off(parameter) : exception;
	}
}