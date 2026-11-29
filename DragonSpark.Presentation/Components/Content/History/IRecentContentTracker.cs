using DragonSpark.Model;
using DragonSpark.Model.Commands;
using DragonSpark.Model.Selection.Stores;

namespace DragonSpark.Presentation.Components.Content.History;

public interface IRecentContentTracker<T> : IPopAware<ComponentKeyInput, ExistingContentResult<T>>,
                                            IAssign<ComponentEntryKey, T?>;
// TODO
public sealed class EmptyRecentContentTracker<T> : IRecentContentTracker<T>
{
	public static EmptyRecentContentTracker<T> Default { get; } = new();

	EmptyRecentContentTracker() {}

	public bool TryPop(ComponentKeyInput parameter, out ExistingContentResult<T> result)
	{
		result = default;
		return false;
	}

	public void Execute(Pair<ComponentEntryKey, T?> parameter) {}
}