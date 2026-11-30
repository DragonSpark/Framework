using DragonSpark.Model.Selection.Conditions;

namespace DragonSpark.Application.AspNet.Security.Identity.Authentication;

public interface ISecurityUpdated<T> : ICondition<SecurityUpdatedInput<T>> where T : IdentityUser;