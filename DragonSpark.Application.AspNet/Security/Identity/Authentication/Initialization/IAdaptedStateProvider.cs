using DragonSpark.Model.Operations.Allocated;
using Microsoft.AspNetCore.Components.Authorization;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication.Initialization;

public interface IAdaptedStateProvider : IAllocatedResult<AuthenticationState>;