using DragonSpark.Model.Sequences;

namespace DragonSpark.Presentation.Components.Rendering;

sealed class DefaultClientLibraries : Instances<string>
{
	public static DefaultClientLibraries Default { get; } = new();

	DefaultClientLibraries() : base("matBlazor.matButton") {}
}