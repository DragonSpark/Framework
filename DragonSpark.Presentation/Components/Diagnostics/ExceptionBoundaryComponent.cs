using DragonSpark.Application.Diagnostics;
using DragonSpark.Compose;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Exception = System.Exception;

namespace DragonSpark.Presentation.Components.Diagnostics;

public sealed class ExceptionBoundaryComponent : ErrorBoundary
{
	[Parameter]
	public required IReportedTypeAware? ReportedType { get; set; }

	[Inject] IExceptionLogger Default { get; set; } = null!;

	[Parameter]
	public required IExceptionLogger? Logger { get; set; }

	protected override Task OnErrorAsync(Exception exception)
	{
		var logger = Logger ?? Default;
		return logger.Allocate(new(ReportedType?.Get() ?? GetType(), exception));
	}
}