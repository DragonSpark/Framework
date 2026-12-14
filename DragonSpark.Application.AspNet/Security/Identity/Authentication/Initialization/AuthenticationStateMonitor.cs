using Microsoft.AspNetCore.Components.Authorization;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication.Initialization;

sealed class AuthenticationStateMonitor : IAuthenticationStateMonitor, IDisposable
{
	readonly AuthenticationStateChangedHandler _handler;
	readonly AuthenticationStateProvider       _provider;

	public AuthenticationStateMonitor(AuthenticationStateProvider provider, HandleStateChange change)
		: this(provider, change.Execute) {}

	public AuthenticationStateMonitor(AuthenticationStateProvider provider, AuthenticationStateChangedHandler handler)
	{
		_provider = provider;
		_handler  = handler;
	}

	public ValueTask Get(CancellationToken parameter)
	{
		_provider.AuthenticationStateChanged += _handler;
		return ValueTask.CompletedTask;
	}

	public void Dispose()
	{
		_provider.AuthenticationStateChanged -= _handler;
	}
}