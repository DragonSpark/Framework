using Microsoft.FluentUI.AspNetCore.Components;

namespace DragonSpark.Presentation.Components.Forms;

public sealed class FluentTextField : FluentTextInput
{
	public FluentTextField(LibraryConfiguration configuration) : this(configuration, DefaultSize.Default) {}

	public FluentTextField(LibraryConfiguration configuration, TextInputSize size) : base(configuration) => Size = size;
}