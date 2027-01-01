using Microsoft.AspNetCore.Components;

namespace DragonSpark.Presentation.Components;

public class ExtendedComponentBase : ComponentBase
{
	[Parameter]
	public required string Id { get; set; }

	[Parameter(CaptureUnmatchedValues = true)]
	public required Dictionary<string, object?> AdditionalAttributes { get; set; }

	[Parameter]
	public virtual string? Class { get; set; }

	[Parameter]
	public virtual string? Style { get; set; }
}