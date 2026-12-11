using DragonSpark.Composition;
using DragonSpark.Model.Commands;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.Extensions.DependencyInjection;

namespace DragonSpark.Presentation.Environment;

sealed class Registrations : ICommand<IServiceCollection>
{
	public static Registrations Default { get; } = new();

	Registrations() {}

	public void Execute(IServiceCollection parameter)
	{
		parameter.Start<CircuitHandler>()
		         .Forward<ContextAwareCircuitHandler>()
		         .Scoped()
		         //
		         .Then.Start<CircuitHandler>()
		         .Forward<RenderAwareCircuitHandler>()
		         .Scoped()
		         //
		         .Then.Start<PropagatedClient>()
		         .Scoped()
		         //
		         .Then.Start<IClientLibrariesReady>()
		         .Forward<ClientLibrariesReady>()
		         .Decorate<AgentAwareClientLibraries>()
		         .Scoped();
	}
}