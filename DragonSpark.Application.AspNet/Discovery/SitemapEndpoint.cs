using DragonSpark.Compose;
using DragonSpark.Model.Operations.Results.Stop;
using DragonSpark.Model.Sequences;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;

namespace DragonSpark.Application.AspNet.Discovery;

public abstract class SitemapEndpoint : IStopAware<IResult>
{
	readonly IStopAware<byte[]> _bytes;
	readonly string             _contentType;

	protected SitemapEndpoint(IArray<SitemapEntry> entries, IMemoryCache memory)
		: this(entries, SitemapGenerator.Default, memory) {}

	protected SitemapEndpoint(IArray<SitemapEntry> entries, ISitemapGenerator generator, IMemoryCache memory)
		: this(entries.Then()
		              .Accept<CancellationToken>()
		              .Select(x => x.Open())
		              .Introduce()
		              .Select(x => generator.Get(new(x.Item2, x.Item1)))
		              .Then()
		              .Store()
		              .In(memory)
		              .For(TimeSpan.FromDays(1))
		              .Using<SitemapEndpoint>()
		              .Protecting()
		              .Out(), "application/xml; charset=utf-8") {}

	protected SitemapEndpoint(IStopAware<byte[]> bytes, string contentType)
	{
		_bytes       = bytes;
		_contentType = contentType;
	}

	public async ValueTask<IResult> Get(CancellationToken parameter)
	{
		var bytes = await _bytes.Off(parameter);
		return Results.Bytes(bytes, _contentType);
	}
}