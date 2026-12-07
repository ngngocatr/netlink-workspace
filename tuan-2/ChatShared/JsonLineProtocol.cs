using System.Text.Json;

namespace ChatShared;

public static class JsonLineProtocol
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static async Task SendAsync(StreamWriter writer, SemaphoreSlim sendLock, ChatMessage message, CancellationToken cancellationToken = default)
    {
        string json = JsonSerializer.Serialize(message, JsonOptions);
        await sendLock.WaitAsync(cancellationToken);
        try
        {
            await writer.WriteLineAsync(json.AsMemory(), cancellationToken);
            await writer.FlushAsync(cancellationToken);
        }
        finally { sendLock.Release(); }
    }

    public static async Task<ChatMessage?> ReadAsync(StreamReader reader, CancellationToken cancellationToken = default)
    {
        string? json = await reader.ReadLineAsync(cancellationToken);
        return json is null ? null : JsonSerializer.Deserialize<ChatMessage>(json, JsonOptions);
    }
}
