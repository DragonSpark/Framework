using DragonSpark.Compose;
using DragonSpark.Model.Operations.Selection;
using DragonSpark.Model.Selection;
using Microsoft.AspNetCore.Components.Authorization;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication;

sealed class ExitAwareState<T> : ISelecting<AuthenticationState<T>, AuthenticationState> where T : IdentityUser
{
	readonly ISelect<CurrentProfileStateInput, ProfileStatus> _state;
	readonly IBroadcastSignOut                                    _exit;
	readonly AuthenticationState                              _default;

	public ExitAwareState(IBroadcastSignOut exit)
		: this(GetProfileStatus.Default, exit, AuthenticationState<T>.Default) {}

	public ExitAwareState(ISelect<CurrentProfileStateInput, ProfileStatus> state, IBroadcastSignOut exit,
	                      AuthenticationState @default)
	{
		_state   = state;
		_exit    = exit;
		_default = @default;
	}

	public async ValueTask<AuthenticationState> Get(AuthenticationState<T> parameter)
	{
		if (_state.Get(parameter) is ProfileStatus.Invalid)
		{
			await _exit.Off(SignOutMessage.Default);
			return _default;
		}

		return parameter;
	}
}