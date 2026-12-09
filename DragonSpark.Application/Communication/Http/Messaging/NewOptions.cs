using DragonSpark.Model.Selection;
using Refit;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace DragonSpark.Application.Communication.Http.Messaging;

public sealed class NewOptions : ISelect<JsonNamingPolicy?, JsonSerializerOptions>
{
    public static NewOptions Default { get; } = new();

    NewOptions() {}

    public JsonSerializerOptions Get(JsonNamingPolicy? parameter)
    {
        var result = SystemTextJsonContentSerializer.GetDefaultJsonSerializerOptions();
        result.PropertyNamingPolicy = parameter;
        result.TypeInfoResolverChain.Add(new DefaultJsonTypeInfoResolver());
        return result;
    }
}