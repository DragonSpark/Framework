using DragonSpark.Compose;
using DragonSpark.Model.Commands;
using DragonSpark.Model.Operations;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication.Initialization;

sealed class HandleStateChange : ICommand<Task<AuthenticationState>>, IOperation<Task<AuthenticationState>>
{
	readonly IAdapters                    _adapters;
	readonly IProcessAuthenticationUpdate _update;
	readonly ILogger<HandleStateChange>   _log;

	public HandleStateChange(IAdapters adapters, IProcessAuthenticationUpdate update, ILogger<HandleStateChange> log)
	{
		_adapters = adapters;
		_update   = update;
		_log      = log;
	}

	public ValueTask Get(Task<AuthenticationState> parameter)
	{
		var adapted = _adapters.Get(parameter);
		return _update.Get(adapted);
	}

	public void Execute(Task<AuthenticationState> parameter)
	{
		Get(parameter)
			.AsTask()
			.ContinueWith(x =>
			              {
				              if (x.IsFaulted)
				              {
					              _log.LogError(x.Exception,
					                            "A problem was encountered when handling authentication update");
				              }
			              }, TaskContinuationOptions.ExecuteSynchronously | TaskContinuationOptions.OnlyOnFaulted);
	}
}