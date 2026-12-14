using System.Security.Claims;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication;

public readonly record struct SignOutInput(ClaimsPrincipal User, string ReturnAddress = "/");