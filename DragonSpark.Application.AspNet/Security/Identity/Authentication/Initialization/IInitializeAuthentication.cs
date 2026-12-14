using DragonSpark.Model.Operations.Stop;
using System.Security.Claims;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication.Initialization;

public interface IInitializeAuthentication : IStopAware<ClaimsPrincipal>;