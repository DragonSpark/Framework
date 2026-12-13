using DragonSpark.Model.Selection.Conditions;
using System.Buffers;
using System.Security.Claims;

namespace DragonSpark.Application.Security.Identity;

public sealed class IsApplicationPrincipal : ICondition<ClaimsPrincipal>
{
	public static IsApplicationPrincipal Default { get; } = new();

	IsApplicationPrincipal()
		: this(SearchValues.Create(WellKnownApplicationSchemes.Default.Get().Open(),
		                           StringComparison.OrdinalIgnoreCase),
		       "http://schemas.microsoft.com/claims/authnmethodsreferences") {}

	readonly SearchValues<string> _schemes;
	readonly string               _amr;

	public IsApplicationPrincipal(SearchValues<string> schemes, string amr)
	{
		_schemes = schemes;
		_amr     = amr;
	}

	public bool Get(ClaimsPrincipal parameter)
		=> parameter.Identity?.AuthenticationType is {} scheme
		   && (_schemes.Contains(scheme) || parameter.FindFirstValue(_amr) is not {} amr || _schemes.Contains(amr));
}