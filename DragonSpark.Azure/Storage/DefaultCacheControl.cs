namespace DragonSpark.Azure.Storage;

sealed class DefaultCacheControl : Text.Text
{
	public static DefaultCacheControl Default { get; } = new();

	DefaultCacheControl() : base(CacheControl.Default.Get(new(DefaultContentExpiration.Default))) {}
}