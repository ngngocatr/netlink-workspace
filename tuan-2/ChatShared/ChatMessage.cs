namespace ChatShared;

public class ChatMessage
{
    public string Type { get; set; } = string.Empty;
    public string From { get; set; } = string.Empty;
    public string To { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string TransferId { get; set; } = string.Empty;
    public string Data { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public long BytesTransferred { get; set; }
}

public static class MessageTypes
{
    public const string Login = "LOGIN";
    public const string LoginResult = "LOGIN_RESULT";
    public const string OnlineList = "ONLINE_LIST";
    public const string ServerMessage = "SERVER_MESSAGE";
    public const string PrivateMessage = "PRIVATE_MESSAGE";
    public const string FileOffer = "FILE_OFFER";
    public const string FileAccept = "FILE_ACCEPT";
    public const string FileReject = "FILE_REJECT";
    public const string FileData = "FILE_DATA";
    public const string FileEnd = "FILE_END";
    public const string Error = "ERROR";
}
