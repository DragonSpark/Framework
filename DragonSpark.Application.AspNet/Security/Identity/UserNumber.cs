using DragonSpark.Application.Security.Identity;
using DragonSpark.Model.Selection;
using DragonSpark.Model.Selection.Conditions;
using System.Security.Claims;

namespace DragonSpark.Application.AspNet.Security.Identity;

sealed class UserNumber : ISelect<ClaimsPrincipal, uint?>
{
	public static UserNumber Default { get; } = new();

	UserNumber() : this(IsApplicationPrincipal.Default, ClaimTypes.NameIdentifier) {}

	readonly ICondition<ClaimsPrincipal> _application;
	readonly string                      _claim;

	public UserNumber(ICondition<ClaimsPrincipal> application, string claim)
	{
		_application = application;
		_claim       = claim;
	}

	public uint? Get(ClaimsPrincipal parameter)
		=> _application.Get(parameter) && parameter.FindFirstValue(_claim) is {} name
		                               && uint.TryParse(name, out var result)
			   ? result
			   : null;
}