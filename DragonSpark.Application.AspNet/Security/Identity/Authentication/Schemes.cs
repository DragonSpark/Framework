using DragonSpark.Compose;
using DragonSpark.Model.Operations.Results;
using DragonSpark.Model.Sequences;
using NetFabric.Hyperlinq;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication;

public sealed class Schemes<T> : IResulting<Array<string>> where T : class
{
	readonly IAuthentications<T> _authentication;

	public Schemes(IAuthentications<T> authentication) => _authentication = authentication;

	public async ValueTask<Array<string>> Get()
	{
		using var authentication = _authentication.Get();
		var       schemes = await authentication.Subject.GetExternalAuthenticationSchemesAsync().Off();
		var       result = schemes.AsValueEnumerable().Select(x => x.Name).ToArray();
		return result;
	}
}