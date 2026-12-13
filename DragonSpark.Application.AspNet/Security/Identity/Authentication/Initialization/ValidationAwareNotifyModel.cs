using DragonSpark.Compose;
using DragonSpark.Model.Results;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication.Initialization;

sealed class ValidationAwareNotifyModel<T> : INotifyModel<T> where T : IdentityUser
{
	readonly INotifyModel<T>                   _previous;
	readonly IMutable<AuthenticationState<T>?> _current;

	public ValidationAwareNotifyModel(INotifyModel<T> previous)
		: this(previous, new Variable<AuthenticationState<T>>(AuthenticationState<T>.Default)) {}

	public ValidationAwareNotifyModel(INotifyModel<T> previous, IMutable<AuthenticationState<T>?> current)
	{
		_previous = previous;
		_current  = current;
	}

	public ValueTask Get(AuthenticationState<T> parameter)
	{
		var current = _current.Get().Verify();
		if (_current.Assign(parameter) && SecurityUpdated<T>.Default.Get(new(current, parameter)))
		{
			return _previous.Get(parameter);
		}

		return ValueTask.CompletedTask;
	}
}