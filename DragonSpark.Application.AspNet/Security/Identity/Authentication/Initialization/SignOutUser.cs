using DragonSpark.Model.Operations;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication.Initialization;

sealed class SignOutUser : IOperation<ClaimsPrincipal>
{
	readonly AuthenticationStore _store;
	readonly AuthenticationState _default;
	readonly IBroadcastSignOut   _broadcast;

	public SignOutUser(AuthenticationStore store, IDefaultState state, IBroadcastSignOut broadcast)
		: this(store, state.Get(), broadcast) {}

	public SignOutUser(AuthenticationStore store, AuthenticationState @default, IBroadcastSignOut broadcast)
	{
		_store     = store;
		_default   = @default;
		_broadcast = broadcast;
	}

	public ValueTask Get(ClaimsPrincipal parameter)
	{
		_store.Execute(_default);
		return _broadcast.Get(SignOutMessage.Default);
	}
}