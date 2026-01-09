using SuperHeroAPI.DTOs;
using System.Net;
using System.Text.Json;

namespace SuperHeroAPI.Middleware
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        public ErrorHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var response = new ResponseDto<string>(
                    HttpStatusCode.InternalServerError,
                    new List<string> { ex.Message},
                    "There was an error");

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)response.StatusCode;

                var json = JsonSerializer.Serialize(response);

                await context.Response.WriteAsync(json);
            }
        }
    }
}
