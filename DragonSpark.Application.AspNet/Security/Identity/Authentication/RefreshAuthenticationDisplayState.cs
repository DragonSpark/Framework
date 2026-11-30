using DragonSpark.Application.AspNet.Security.Identity.Model;
using DragonSpark.Compose;
using DragonSpark.Model.Operations.Selection.Conditions;
using System.Security.Claims;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication;

public sealed class RefreshAuthenticationDisplayState<T> : IDepending<ClaimsPrincipal> where T : IdentityUser
{
	readonly IClearAuthenticationState _clear;
	readonly AuthenticationStore       _store;
	readonly ISecurityUpdated<T>       _updated;

	public RefreshAuthenticationDisplayState(IClearAuthenticationState clear, AuthenticationStore store)
		: this(clear, store, SecurityUpdated<T>.Default) {}

	public RefreshAuthenticationDisplayState(IClearAuthenticationState clear, AuthenticationStore store,
	                                         ISecurityUpdated<T> updated)
	{
		_clear   = clear;
		_store   = store;
		_updated = updated;
	}

	public async ValueTask<bool> Get(ClaimsPrincipal parameter)
	{
		var previous = await _store.Off() as AuthenticationState<T>;

		if (parameter.Number() is {} number)
		{
			_clear.Execute(number);
		}

		var next   = await _store.Off();
		var result = previous is not null && next is AuthenticationState<T> n && _updated.Get(new(previous, n));
		if (result)
		{
			_store.Execute(next);
		}

		return result;
	}
}