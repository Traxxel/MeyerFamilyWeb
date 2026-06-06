namespace XXXYYYZZZ.Web.Services;

public sealed class BrowserApiResponse
{
    public bool Ok { get; set; }
    public int Status { get; set; }
    public string Text { get; set; } = string.Empty;
    public string ErrorCode { get; set; } = string.Empty;
}
