using DragonSpark.Compose;
using DragonSpark.Model.Operations;
using System.Security.Claims;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication.Initialization;

sealed class ValidateUser : IValidateUser
{
	readonly IValidationServices _validation;
	readonly SignOutUser         _exit;

	public ValidateUser(IValidationServices validation, SignOutUser exit)
	{
		_validation = validation;
		_exit       = exit;
	}

	public async ValueTask<bool> Get(Stop<ClaimsPrincipal> parameter)
	{
		var (subject, _) = parameter;
		var result = await _validation.Get(subject).On();
		if (!result)
		{
			await _exit.Off(parameter);
		}

		return result;
	}
}