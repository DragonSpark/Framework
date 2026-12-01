using DragonSpark.Model.Operations.Selection.Stop;

namespace DragonSpark.Application.AspNet.Discovery;

public interface ISitemapGenerator : IStopAware<IReadOnlyList<SitemapEntry>, byte[]>;