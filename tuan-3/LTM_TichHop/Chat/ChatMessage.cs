namespace ChatShared;

public class ChatMessage
{
    public string Type { get; set; } = string.Empty;
    public string From { get; set; } = string.Empty;
    public string To { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

public static class MessageTypes
{
    public const string Login = "LOGIN";
    public const string LoginResult = "LOGIN_RESULT";
    public const string OnlineList = "ONLINE_LIST";
    public const string ServerMessage = "SERVER_MESSAGE";
    public const string PrivateMessage = "PRIVATE_MESSAGE";
    public const string Error = "ERROR";
}
