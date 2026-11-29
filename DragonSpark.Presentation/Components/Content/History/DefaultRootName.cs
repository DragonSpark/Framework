namespace DragonSpark.Presentation.Components.Content.History;

public sealed class DefaultRootName : DragonSpark.Text.Text
{
	public static DefaultRootName Default { get; } = new();

	DefaultRootName() : base("RootScope") {}
}