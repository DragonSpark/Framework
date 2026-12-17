using DragonSpark.Compose;
using DragonSpark.Model.Operations;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace DragonSpark.Application.AspNet.Security.Identity.Model.Authenticators;

sealed class StateAwareAddExternalSignin : IAddExternalSignin
{
	readonly IAddExternalSignin        _previous;
	readonly IClearAuthenticationState _clear;

	public StateAwareAddExternalSignin(IAddExternalSignin previous, IClearAuthenticationState clear)
	{
		_previous = previous;
		_clear    = clear;
	}

	public async ValueTask<IdentityResult?> Get(Stop<ClaimsPrincipal> parameter)
	{
		var result = await _previous.Off(parameter);
		if (result?.Succeeded == true && parameter.Subject.Number() is {} number)
		{
			_clear.Execute(number);
		}

		return result;
	}
}