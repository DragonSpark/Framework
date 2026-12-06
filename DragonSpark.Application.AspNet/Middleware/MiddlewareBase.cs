using JetBrains.Annotations;
using Microsoft.AspNetCore.Http;

namespace DragonSpark.Application.AspNet.Middleware;

public abstract class MiddlewareBase : IMiddleware
{
	public abstract Task Get(MiddlewareInput parameter);

	public Task Get(HttpContext context, RequestDelegate next) => Get(new(context, next));

	[UsedImplicitly]
	public Task InvokeAsync(HttpContext context, RequestDelegate next) => Get(context, next);
}