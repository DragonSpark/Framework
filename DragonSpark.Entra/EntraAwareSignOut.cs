using DragonSpark.Application.AspNet.Security;
using DragonSpark.Application.AspNet.Security.Identity.Authentication;
using DragonSpark.Compose;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace DragonSpark.Entra;

sealed class EntraAwareSignOut : ISignOut
{
	readonly ISignOut        _previous;
	readonly ICurrentContext _context;

	public EntraAwareSignOut(ISignOut previous, ICurrentContext context)
	{
		_previous = previous;
		_context  = context;
	}

	public async ValueTask Get(ClaimsPrincipal parameter)
	{
		await _previous.Off(parameter);

		_context.Get()
		        .Response.Cookies.Delete("AppServiceAuthSession", new()
		        {
			        Path     = "/",
			        Secure   = true,
			        HttpOnly = true,
			        SameSite = SameSiteMode.Lax
		        });
	}
}