using DragonSpark.Model.Selection;
using JetBrains.Annotations;
using Serilog;
using SerilogTracing;

namespace DragonSpark.Diagnostics;

public class Trace<T> : ISelect<T, LoggerActivity>
{
	readonly ILogger _logger;
	readonly string  _template;

	protected Trace(ILogger logger, string template)
	{
		_logger   = logger;
		_template = template;
	}

	[MustDisposeResource] // ReSharper disable once TemplateIsNotCompileTimeConstantProblem
	public LoggerActivity Get(T parameter) => _logger.StartActivity(_template, parameter);
}