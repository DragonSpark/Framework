using DragonSpark.Model.Results;
using Microsoft.AspNetCore.Components;

namespace DragonSpark.Presentation.Model;

public sealed class Signal : Variable<EventCallback?>
{
	public Task Fire() => Get() is {} callback ? callback.Invoke() : Task.CompletedTask;
}