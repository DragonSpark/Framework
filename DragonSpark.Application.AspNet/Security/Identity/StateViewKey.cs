using DragonSpark.Application.Compose.Store;

namespace DragonSpark.Application.AspNet.Security.Identity;

sealed class StateViewKey : Key<uint>
{
	public static StateViewKey Default { get; } = new();

	StateViewKey() : base(typeof(StateViewKey), x => x.ToString()) {}
}