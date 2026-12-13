using DragonSpark.Compose;
using Microsoft.AspNetCore.Components.Authorization;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication.Initialization;

sealed class Notify<T> : INotify where T : IdentityUser
{
	readonly INotify         _previous;
	readonly INotifyModel<T> _notify;

	public Notify(INotify previous, INotifyModel<T> notify)
	{
		_previous = previous;
		_notify   = notify;
	}

	public async ValueTask Get(Task<AuthenticationState> parameter)
	{
		if (await parameter.Off() is AuthenticationState<T> user)
		{
			await _notify.Off(user);
		}

		await _previous.Off(parameter);
	}
}

sealed class Notify : INotify
{
	readonly AuthenticationStateSource _source;

	public Notify(AuthenticationStateSource source) => _source = source;

	public ValueTask Get(Task<AuthenticationState> parameter) => _source.NotifyChangedAsync(parameter).ToOperation();
}