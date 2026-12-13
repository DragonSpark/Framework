using DragonSpark.Compose;
using DragonSpark.Model.Operations.Allocated;
using Microsoft.AspNetCore.Components.Authorization;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication.Initialization;

sealed class AdaptedStateProvider : IAllocatedResult<AuthenticationState>
{
	readonly AuthenticationStateProvider _provider;
	readonly IAdapters                   _adapters;

	public AdaptedStateProvider(AuthenticationStateProvider provider, IAdapters adapters)
	{
		_provider = provider;
		_adapters = adapters;
	}

	public Task<AuthenticationState> Get()
	{
		var previous = _provider.GetAuthenticationStateAsync();
		return _adapters.Get(previous);
	}
}

sealed class AdaptedStateProvider<T> : IAdaptedStateProvider where T : IdentityUser
{
	readonly AdaptedStateProvider _previous;
	readonly INotifyModel<T>      _notify;

	public AdaptedStateProvider(AdaptedStateProvider previous, INotifyModel<T> notify)
	{
		_previous = previous;
		_notify   = notify;
	}

	public async Task<AuthenticationState> Get()
	{
		var result = await _previous.On();
		if (result is AuthenticationState<T> state)
		{
			await _notify.Off(state);
		}

		return result;
	}
}