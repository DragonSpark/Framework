using DragonSpark.Compose;
using DragonSpark.Model.Operations;
using DragonSpark.Model.Operations.Selection.Stop;
using DragonSpark.Model.Operations.Stop;
using DragonSpark.Model.Selection;
using Medallion.Threading;

namespace DragonSpark.Application.AspNet.Runtime;

public class Locking<T> : IStopAware<T>
{
	readonly IStopAware<T>                                                  _previous;
	readonly ISelect<Stop<T>, ValueTask<IDistributedSynchronizationHandle>> _lock;

	protected Locking(IStopAware<T> previous, IDistributedLock @lock)
		: this(previous, @lock.Then().Accept<Stop<T>>(x => x).Out()) {}

	protected Locking(IStopAware<T> previous, IDistributedLock<T> @lock) : this(previous, A.Selection(@lock)) {}

	protected Locking(IStopAware<T> previous, ISelect<Stop<T>, ValueTask<IDistributedSynchronizationHandle>> @lock)
	{
		_previous = previous;
		_lock     = @lock;
	}

	public async ValueTask Get(Stop<T> parameter)
	{
		await using var @lock = await _lock.Off(parameter);
		await _previous.Off(parameter);
	}
}

public class Locking<TIn, TOut> : IStopAware<TIn, TOut>
{
	readonly IStopAware<TIn, TOut>                                            _previous;
	readonly ISelect<Stop<TIn>, ValueTask<IDistributedSynchronizationHandle>> _lock;

	protected Locking(IStopAware<TIn, TOut> previous, IDistributedLock @lock)
		: this(previous, @lock.Then().Accept<Stop<TIn>>(x => x).Out()) {}

	protected Locking(IStopAware<TIn, TOut> previous, IDistributedLock<TIn> @lock) 
		: this(previous, A.Selection(@lock)) {}

	protected Locking(IStopAware<TIn, TOut> previous,
	                  ISelect<Stop<TIn>, ValueTask<IDistributedSynchronizationHandle>> @lock)
	{
		_previous = previous;
		_lock     = @lock;
	}

	public async ValueTask<TOut> Get(Stop<TIn> parameter)
	{
		await using var @lock = await _lock.Off(parameter);
		return await _previous.Off(parameter);
	}
}