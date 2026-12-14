using DragonSpark.Application.AspNet.Security.Identity.Model;
using DragonSpark.Compose;
using System.Security.Claims;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication;

public sealed class SignOutUser<T> : ISignOutUser where T : class
{
	readonly IAuthentications<T>       _authentications;
	readonly IClearAuthenticationState _state;

	public SignOutUser(IAuthentications<T> authentications, IClearAuthenticationState state)
	{
		_authentications = authentications;
		_state           = state;
	}

	public async ValueTask Get(ClaimsPrincipal parameter)
	{
		using var authentication = _authentications.Get();

		if (parameter.Number() is {} number)
		{
			_state.Execute(number);
		}

		await authentication.Subject.SignOutAsync().Off();
	}
}