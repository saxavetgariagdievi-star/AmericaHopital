using Microsoft.Identity.Client;

namespace MedicalServicePlatform.Response
{
    public class ApiResponse
    {
        public bool Status { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }
        public List<string> Errors { get; set; } = new();
    }
}