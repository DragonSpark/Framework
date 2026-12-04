namespace DragonSpark.Azure.Storage;

public readonly record struct CacheControlInput(TimeSpan Duration, CacheControlType Type = CacheControlType.Private);