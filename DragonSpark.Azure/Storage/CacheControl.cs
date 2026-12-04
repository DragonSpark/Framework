using DragonSpark.Text;

namespace DragonSpark.Azure.Storage;

public sealed class CacheControl : Formatter<CacheControlInput>
{
	public static CacheControl Default { get; } = new();

	CacheControl() : base(x => x.Duration == TimeSpan.Zero
		                           ? "no-cache, no-store, must-revalidate"
		                           : $"{x.Type.ToString().ToLowerInvariant()}, max-age={x.Duration.TotalSeconds:0}") {}
}
// TODO

public enum CacheControlType : byte { Private, Public }

public readonly record struct CacheControlInput(TimeSpan Duration, CacheControlType Type = CacheControlType.Private);