using DragonSpark.Compose;
using DragonSpark.Model.Results;
using Microsoft.Extensions.Hosting;
using Serilog;
using SerilogTracing;

namespace DragonSpark.Diagnostics;

sealed class ConfigureActivities : IHostedService
{
	readonly ActivityListenerConfiguration _configuration;
	readonly ILogger                       _logger;
	readonly IMutable<IDisposable?>        _store;

	public ConfigureActivities(ActivityListenerConfiguration configuration, ILogger logger)
		: this(configuration, logger, new Variable<IDisposable>()) {}

	public ConfigureActivities(ActivityListenerConfiguration configuration, ILogger logger,
	                           IMutable<IDisposable?> store)
	{
		_configuration = configuration;
		_logger        = logger;
		_store         = store;
	}

	public Task StartAsync(CancellationToken cancellationToken)
	{
		_store.Execute(_configuration.TraceTo(_logger));
		return Task.CompletedTask;
	}

	public Task StopAsync(CancellationToken cancellationToken)
	{
		if (_store.TryPop(out var disposable))
		{
			disposable.Dispose();
		}
		return Task.CompletedTask;
	}
}