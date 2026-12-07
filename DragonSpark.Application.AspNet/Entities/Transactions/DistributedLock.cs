using DragonSpark.Compose;
using DragonSpark.Model.Operations;
using Medallion.Threading;
using Medallion.Threading.SqlServer;
using Microsoft.EntityFrameworkCore;

namespace DragonSpark.Application.AspNet.Entities.Transactions;

public abstract class DistributedLock : Runtime.IDistributedLock
{
	readonly SqlDistributedLock _lock;

	protected DistributedLock(DbContext context, string name)
		: this(context.Database.GetConnectionString().Verify(), name) {}

	protected DistributedLock(string connectionString, string name) : this(new(name, connectionString)) {}

	protected DistributedLock(SqlDistributedLock @lock) => _lock = @lock;

	public async ValueTask<IDistributedSynchronizationHandle> Get(CancellationToken parameter)
		=> await _lock.AcquireAsync(cancellationToken: parameter).Off();
}

public abstract class DistributedLock<T> : Runtime.IDistributedLock<T>
{
	readonly ICurrentTransaction _transaction;
	readonly string              _qualifier;
	readonly Func<T, string>     _identifier;

	protected DistributedLock(ICurrentTransaction transaction, Type qualifier, Func<T, string> identifier)
		: this(transaction, qualifier.FullName.Verify(), identifier) {}

	protected DistributedLock(ICurrentTransaction transaction, string qualifier, Func<T, string> identifier)
	{
		_transaction = transaction;
		_qualifier   = qualifier;
		_identifier  = identifier;
	}

	public async ValueTask<IDistributedSynchronizationHandle> Get(Stop<T> parameter)
	{
		var transaction = _transaction.Get();
		var name        = $"{_qualifier}_{_identifier(parameter)}";
		var @lock       = new SqlDistributedLock(name, transaction);
		return await @lock.AcquireAsync(cancellationToken: parameter).Off();
	}
}