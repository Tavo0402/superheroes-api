using System.Net;

namespace SuperHeroAPI.DTOs
{
    public class ResponseDto<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;
        public List<string>? errors { get; set; } = new List<string>();
        public T? Data { get; set; }

        public ResponseDto() {}

        public ResponseDto(T data, string message = "Succesfull operation!")
        {
            Success = true;
            Message = message;
            Data = data;
            StatusCode = HttpStatusCode.OK;
        }

        public ResponseDto(HttpStatusCode statusCode, List<string> errors, string message = "There was an error!")
        {
            Success = false;
            StatusCode = statusCode;
            this.errors = errors;
            Message = message;
        }
    }
}
