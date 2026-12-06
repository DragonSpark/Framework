using DragonSpark.Application.Diagnostics;
using DragonSpark.Compose;
using DragonSpark.Model.Sequences;
using DragonSpark.Presentation.Environment;
using Microsoft.JSInterop;

namespace DragonSpark.Presentation.Components.Diagnostics;

sealed class ClientLibraryAwareExceptionLogger : IExceptionLogger
{
	readonly IExceptionLogger      _previous;
	readonly IClientLibrariesReady _ready;
	readonly Array<string>         _libraries;

	public ClientLibraryAwareExceptionLogger(IExceptionLogger previous, IClientLibrariesReady ready,
	                                         Array<string> libraries)
	{
		_previous  = previous;
		_ready     = ready;
		_libraries = libraries;
	}

	public async ValueTask<Exception> Get(ExceptionInput parameter)
	{
		var (_, exception) = parameter;
		if (exception is JSException { Message: var message }
		    && message.StartsWith("Could not find '", StringComparison.Ordinal)
		    && message.Contains("was undefined", StringComparison.Ordinal))
		{
			using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(3));
			if (!await _ready.Off(new(_libraries, timeout.Token)))
			{
				return exception;
			}
		}
		
		return await _previous.Off(parameter);
	}
}