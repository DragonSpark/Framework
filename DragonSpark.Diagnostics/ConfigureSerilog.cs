using DragonSpark.Composition;
using DragonSpark.Model.Commands;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace DragonSpark.Diagnostics;

sealed class ConfigureSerilog : ICommand<IServiceCollection>
{
	readonly Action<IServiceProvider, LoggerConfiguration> _configure;
	readonly bool                                          _preserveOutputs;

	public ConfigureSerilog(Action<IServiceProvider, LoggerConfiguration> configure, bool preserveOutputs)
	{
		_configure       = configure;
		_preserveOutputs = preserveOutputs;
	}

	public void Execute(IServiceCollection parameter)
	{
		parameter.Start<ConfigureActivities>()
		         .Include(x => x.Dependencies)
		         .Singleton()
		         //
		         .Then.AddSerilog(_configure, writeToProviders: _preserveOutputs)
		         .AddHostedService<ConfigureActivities>();
	}
}