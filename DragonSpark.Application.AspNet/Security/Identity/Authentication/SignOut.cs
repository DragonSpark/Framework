using DragonSpark.Compose;
using DragonSpark.Model.Operations.Stop;
using System.Security.Claims;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication;

sealed class SignOut : StopAware<ClaimsPrincipal>, ISignOut
{
	public SignOut(ISignOutUser previous) : base(previous.AsStop()) {}
}