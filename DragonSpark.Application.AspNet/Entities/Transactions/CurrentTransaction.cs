using DragonSpark.Compose;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

namespace DragonSpark.Application.AspNet.Entities.Transactions;

sealed class CurrentTransaction : ICurrentTransaction
{
	readonly IAmbientContext _context;

	public CurrentTransaction(IAmbientContext context) => _context = context;

	public IDbTransaction Get()
	{
		var context     = _context.Get().Verify("Ambient context is required for distributed lock.");
		var transaction = context.Database.CurrentTransaction.Verify("A transaction is not applied to this context!");
		var result      = transaction.GetDbTransaction();
		return result;
	}
}