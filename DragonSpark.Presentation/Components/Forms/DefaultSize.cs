using Microsoft.FluentUI.AspNetCore.Components;

namespace DragonSpark.Presentation.Components.Forms;

public sealed class DefaultSize : DragonSpark.Model.Results.Instance<TextInputSize>
{
	public static DefaultSize Default { get; } = new();

	DefaultSize() : base((TextInputSize)60) {}
}