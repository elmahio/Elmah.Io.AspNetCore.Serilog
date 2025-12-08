namespace Elmah.Io.AspNetCore.Serilog.AspNetCore.Net10.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
