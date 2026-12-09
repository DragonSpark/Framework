using DragonSpark.Model.Selection.Conditions;
using Microsoft.AspNetCore.Http;

namespace DragonSpark.Entra;

public sealed class IsEasyAuthRequest : ICondition<HttpRequest>
{
	public static IsEasyAuthRequest Default { get; } = new();

	IsEasyAuthRequest() {}

	public bool Get(HttpRequest parameter) => parameter.Headers.ContainsKey("X-MS-CLIENT-PRINCIPAL");
}