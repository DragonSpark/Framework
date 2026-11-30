namespace DragonSpark.Application.AspNet.Security.Identity.Authentication;

public readonly record struct SecurityUpdatedInput<T>(AuthenticationState<T> Previous, AuthenticationState<T> Current)
	where T : IdentityUser;