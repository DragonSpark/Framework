using DragonSpark.Model.Operations.Results.Stop;
using DragonSpark.Model.Operations.Selection.Stop;
using Medallion.Threading;

namespace DragonSpark.Application.AspNet.Runtime;

public interface IDistributedLock : IStopAware<IDistributedSynchronizationHandle>;

public interface IDistributedLock<T> : IStopAware<T, IDistributedSynchronizationHandle>;