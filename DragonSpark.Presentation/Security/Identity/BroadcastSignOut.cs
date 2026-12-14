using DragonSpark.Application.AspNet.Security.Identity.Authentication;
using DragonSpark.Presentation.Components.Eventing;

namespace DragonSpark.Presentation.Security.Identity;

sealed class BroadcastSignOut : IBroadcastSignOut
{
	readonly IPublisher<SignOutMessage> _publisher;

	public BroadcastSignOut(IPublisher<SignOutMessage> publisher) => _publisher = publisher;

	public ValueTask Get(SignOutMessage parameter) => _publisher.Get(parameter);
}