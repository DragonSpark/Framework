using DragonSpark.Compose;
using Microsoft.AspNetCore.Components.Authorization;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication;

sealed class Adapters<T> : IAdapters where T : IdentityUser
{
	readonly IStateViews<T>    _views;
	readonly ExitAwareState<T> _state;

	public Adapters(IStateViews<T> views, ExitAwareState<T> state)
	{
		_views = views;
		_state = state;
	}

	public async Task<AuthenticationState> Get(Task<AuthenticationState> parameter)
	{
		var previous = await parameter.On();
		var user     = previous.User;
		var (state, _) = await _views.On(user);
		var result = await _state.Off(state);
		return result;
	}
}