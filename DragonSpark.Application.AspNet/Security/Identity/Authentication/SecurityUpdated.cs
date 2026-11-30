namespace DragonSpark.Application.AspNet.Security.Identity.Authentication;

public sealed class SecurityUpdated<T> : ISecurityUpdated<T> where T : IdentityUser
{
	public static SecurityUpdated<T> Default { get; } = new();

	SecurityUpdated() {}

	public bool Get(SecurityUpdatedInput<T> parameter)
	{
		var (previous, next) = parameter;
		return previous.User.IsAuthenticated() != next.User.IsAuthenticated()
		       || previous.Profile?.SecurityStamp != next.Profile?.SecurityStamp;
	}
}