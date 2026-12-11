using DragonSpark.Compose;
using DragonSpark.Model.Operations;
using DragonSpark.Model.Sequences;

namespace DragonSpark.Presentation.Environment;

sealed class AgentAwareClientLibraries : IClientLibrariesReady
{
	readonly IsApplicationAgentStore _agent;
	readonly IClientLibrariesReady   _previous;

	public AgentAwareClientLibraries(IsApplicationAgentStore agent, IClientLibrariesReady previous)
	{
		_agent    = agent;
		_previous = previous;
	}

	public async ValueTask<bool> Get(Stop<Array<string>> parameter) => _agent && await _previous.Off(parameter);
}