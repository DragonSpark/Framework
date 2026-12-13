using DragonSpark.Model.Operations;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication.Initialization;

public interface INotifyModel<T> : IOperation<AuthenticationState<T>> where T : IdentityUser;