using DragonSpark.Application.Diagnostics;
using DragonSpark.Compose;
using DragonSpark.Model.Operations.Selection.Conditions;
using DragonSpark.Model.Sequences;
using DragonSpark.Presentation.Environment;

namespace DragonSpark.Presentation.Components.Diagnostics;

sealed class ClientLibraryAwareExceptionLogger : IExceptionLogger
{
	readonly IExceptionLogger      _previous;
	readonly IDepending<Exception> _module;

	public ClientLibraryAwareExceptionLogger(IExceptionLogger previous, IClientLibrariesReady ready,
	                                         Array<string> libraries)
		: this(previous, new ProcessedAsClientModuleException(ready, libraries)) {}

	public ClientLibraryAwareExceptionLogger(IExceptionLogger previous, IDepending<Exception> module)
	{
		_previous = previous;
		_module   = module;
	}

	public async ValueTask<Exception> Get(ExceptionInput parameter)
	{
		var (_, exception) = parameter;
		var loaded = await _module.Off(exception);
		return loaded ? exception : await _previous.Off(parameter);
	}
}