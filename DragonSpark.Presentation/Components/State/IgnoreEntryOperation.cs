using DragonSpark.Compose;
using DragonSpark.Model;
using DragonSpark.Model.Commands;
using DragonSpark.Model.Operations;
using DragonSpark.Model.Results;
using System.Timers;

namespace DragonSpark.Presentation.Components.State;

sealed class IgnoreEntryOperation : IOperation, ICommand, IDisposable
{
	readonly IOperation          _operation;
	readonly Switch              _active, _allowed = true;
	readonly System.Timers.Timer _timer;
	readonly TimeSpan            _duration;

	public IgnoreEntryOperation(IOperation operation) : this(operation, TimeSpan.FromSeconds(1)) {}

	public IgnoreEntryOperation(IOperation operation, TimeSpan duration) : this(operation, false, duration) {}

	public IgnoreEntryOperation(IOperation operation, Switch active, TimeSpan duration)
		: this(operation, active, duration,
		       new System.Timers.Timer { AutoReset = false, Enabled = true, Interval = duration.TotalMilliseconds }) {}

	// ReSharper disable once TooManyDependencies
	public IgnoreEntryOperation(IOperation operation, Switch active, TimeSpan duration, System.Timers.Timer timer)
	{
		_operation     =  operation;
		_active        =  active;
		_duration      =  duration;
		_timer         =  timer;
		_timer.Elapsed += TimerOnElapsed;
	}

	void TimerOnElapsed(object? sender, ElapsedEventArgs e)
	{
		_active.Down();
	}

	public async ValueTask Get()
	{
		if (_allowed && _active.Up())
		{
			_timer.Stop();
			var captured = DateTimeOffset.Now;

			try
			{
				await _operation.On();
			}
			finally
			{
				if (_allowed)
				{
					Resume(captured);
				}
			}
		}
	}

	void Resume(DateTimeOffset parameter)
	{
		var elapsed = DateTimeOffset.Now - parameter;
		if (elapsed < _duration)
		{
			_timer.Interval = (_duration - elapsed).TotalMilliseconds;
			_timer.Start();
		}
		else
		{
			_active.Down();
		}
	}

	public void Execute(None parameter)
	{
		_timer.Stop();
		_active.Down();
	}

	public void Dispose()
	{
		_timer.Elapsed -= TimerOnElapsed;
		_timer.Stop();
		_timer.Dispose();
		_allowed.Down();
	}
}