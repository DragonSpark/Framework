namespace DragonSpark.Application.AspNet.Security.Identity.Authentication;

public sealed record SignOutMessage(string? ReturnUrl = null)
{
	public static SignOutMessage Default { get; } = new();

	public SignOutMessage() : this(default(string?)) {}
}