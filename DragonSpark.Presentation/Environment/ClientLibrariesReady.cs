using DragonSpark.Compose;
using DragonSpark.Model.Operations;
using DragonSpark.Model.Sequences;
using Microsoft.JSInterop;

namespace DragonSpark.Presentation.Environment;

sealed class ClientLibrariesReady : IClientLibrariesReady
{
	readonly IJSRuntime _runtime;

	public ClientLibrariesReady(IJSRuntime runtime) => _runtime = runtime;

	public async ValueTask<bool> Get(Stop<Array<string>> parameter)
	{
		var (subject, stop) = parameter;
		try
		{
			return await _runtime.InvokeAsync<bool>("dragonSpark.ready", stop, [subject.Open()]).Off();
		}
		catch
		{
			return false;
		}
	}
}