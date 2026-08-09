using System.Text;

namespace MackySoft.Testing.Xunit.Json;

internal static class JsonSchemaValidationMessageBuilder
{
    public static string Build (IReadOnlyList<string> errors, string? schemaName)
    {
        StringBuilder builder = new();
        if (string.IsNullOrWhiteSpace(schemaName))
        {
            builder.Append("JSON schema validation failed.");
        }
        else
        {
            builder.Append($"JSON schema validation failed. schema={schemaName}");
        }

        foreach (string error in errors)
        {
            builder.AppendLine();
            builder.Append("- ");
            builder.Append(error);
        }

        return builder.ToString();
    }
}
