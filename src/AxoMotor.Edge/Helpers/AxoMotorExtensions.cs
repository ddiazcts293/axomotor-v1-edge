using System.Text.Json;
using System.Text.Json.Nodes;
using AxoMotor.Edge.Data;
using AxoMotor.Edge.Data.Enums;
using AxoMotor.Edge.Types;

namespace AxoMotor.Edge.Helpers;

internal static class AxoMotorExtensions
{
    public static string GetMySqlEnumString<T>() where T : struct, Enum
    {
        var names = Enum.GetNames<T>().Select(x => $"'{x}'");
        string result = string.Join(", ", names);
        return $"enum({result})";
    }

    public static string? ToJsonString(
        this JsonElement element,
        JsonSerializerOptions? options = default
    ) => element.ValueKind is JsonValueKind.Array or JsonValueKind.Object ?
        JsonObject.Create(element)?.ToJsonString(options) : null;

    public static string[] ExtractTopicLevels(string topic, string filter)
    {
        // abc/def/+ => abc/def/123
        // abc/+/def => abc/123/def
        // +/abc/+ => 123/abc/456
        // aaaa
        // +

        string[] topicLevels = topic.Split('/');
        string[] filterLevels = filter.Split('/');
        if (topicLevels.Length != filterLevels.Length) return [];

        List<string> levels = [];
        foreach (var (filterLevel, topicLevel) in filterLevels.Zip(topicLevels))
        {
            if (filterLevel == "+")
            {
                levels.Add(topicLevel);
            }
            else if (filterLevel != topicLevel)
            {
                levels.Clear();
                break;
            }
        }

        return [.. levels];
    }

    public static async Task CreateDbContext(
        this IServiceScopeFactory factory,
        Func<AxoMotorContext, CancellationToken, Task> func,
        CancellationToken cancellationToken = default
    )
    {
        await using var scope = factory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AxoMotorContext>();
        await func(context, cancellationToken);
    }

    public static bool IsCompleted(this TripStatus status) =>
        status is TripStatus.Finished or
            TripStatus.Cancelled or
            TripStatus.Aborted or
            TripStatus.GpsSignalLost;

    public static T ThrowIfNull<T>(this T? obj) =>
        obj ?? throw new InvalidMessagePayloadException("Incomplete message");
}
