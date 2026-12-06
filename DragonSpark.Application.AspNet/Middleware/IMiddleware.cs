using DragonSpark.Model.Operations.Allocated;
using Microsoft.AspNetCore.Http;

namespace DragonSpark.Application.AspNet.Middleware;

public interface IMiddleware : IAllocated<MiddlewareInput>, Microsoft.AspNetCore.Http.IMiddleware
{
	Task Get(HttpContext context, RequestDelegate next);
}