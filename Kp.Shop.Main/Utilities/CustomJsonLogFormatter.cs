using System.Text.Encodings.Web;
using System.Text.Json;
using Serilog.Events;
using Serilog.Formatting;

namespace Kp.Shop.Main.Utilities;

public class CustomJsonLogFormatter : ITextFormatter
{
    private readonly JsonSerializerOptions _jsonSerializerOptions = new()
    {
        DictionaryKeyPolicy = JsonNamingPolicy.SnakeCaseLower,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public void Format(LogEvent logEvent, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(logEvent);
        ArgumentNullException.ThrowIfNull(output);
        
        var logObject = new Dictionary<string, object?>
        {
            ["timestamp"] = logEvent.Timestamp,
            ["level"] = ConvertToFriendlyLevelName(logEvent.Level.ToString()),
            ["message"] = logEvent.RenderMessage(),
            ["trace_id"] = logEvent.TraceId?.ToString(),
            ["span_id"] = logEvent.SpanId?.ToString(),
            ["exception"] = logEvent.Exception?.ToString()
        };

        foreach (var property in logEvent.Properties)
        {
            logObject[property.Key] = UnwrapLogEventValue(property.Value);
        }

        logObject = logObject
            .Where(x => x.Value is not null)
            .ToDictionary(x => x.Key, x => x.Value);

        var logString = JsonSerializer.Serialize(logObject, _jsonSerializerOptions);

        output.WriteLine(logString);
    }

    public static string ConvertToFriendlyEnvName(string name)
    {
        return name switch
        {
            "Development" => "dev",
            "Staging" => "stage",
            "Production" => "prod",
            _ => "undefined"
        };
    }

    private static string ConvertToFriendlyLevelName(string name)
    {
        return name switch
        {
            "Verbose" => "verbose",
            "Debug" => "debug",
            "Information" => "info",
            "Trace" => "trace",
            "Warning" => "warn",
            "Error" => "error",
            "Fatal" => "fatal",
            _ => "undef"
        };
    }

    private static object? UnwrapLogEventValue(LogEventPropertyValue value)
    {
        return value switch
        {
            ScalarValue sv => sv.Value, // если это строка или число — берём "чистое" значение
            SequenceValue seq => seq.Elements.Select(UnwrapLogEventValue).ToArray(),
            StructureValue st => st.Properties.ToDictionary(x => x.Name, x => UnwrapLogEventValue(x.Value)),
            DictionaryValue dv => dv.Elements.ToDictionary(
                x => x.Key.Value?.ToString() ?? string.Empty,
                x => UnwrapLogEventValue(x.Value)),
            _ => value.ToString()
        };
    }
}
