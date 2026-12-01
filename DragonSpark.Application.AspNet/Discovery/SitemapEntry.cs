namespace DragonSpark.Application.AspNet.Discovery;

public readonly record struct SitemapEntry(string Location, DateTimeOffset LastModified);