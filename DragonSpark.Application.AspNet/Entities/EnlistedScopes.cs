using DragonSpark.Runtime;
using JetBrains.Annotations;

namespace DragonSpark.Application.AspNet.Entities;

sealed class EnlistedScopes : IEnlistedScopes
{
	readonly IScopes         _previous;
	readonly IAmbientContext _context;
	readonly IDisposable     _empty;

	public EnlistedScopes(IScopes previous, IAmbientContext context)
		: this(previous, context, EmptyDisposable.Default) {}

	public EnlistedScopes(IScopes previous, IAmbientContext context, IDisposable empty)
	{
		_previous = previous;
		_context  = context;
		_empty    = empty;
	}

	[MustDisposeResource]
	public Scope Get() => _context.Get() is {} enlisted ? new(enlisted, _empty) : _previous.Get();
}