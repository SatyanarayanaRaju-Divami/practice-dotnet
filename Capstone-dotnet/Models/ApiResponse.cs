namespace Capstone_dotnet.Models
{
    public class ApiResponse<T>
    {
        public string TraceId { get; set; }
        public T Data { get; set; }

        public ApiResponse(string traceId, T data)
        {
            TraceId = traceId;
            Data = data;
        }
    }
}
