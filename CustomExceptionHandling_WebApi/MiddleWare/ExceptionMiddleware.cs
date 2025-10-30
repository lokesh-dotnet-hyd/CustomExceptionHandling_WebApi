using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace CustomExceptionHandling_WebApi.MiddleWare
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            int statusCode = 500;
            string message = "An error occurred.";

            // Customize messages based on exception type
            if (exception is DivideByZeroException)
            {
                message = "Cannot divide by zero.";
            }
            else if (exception is NullReferenceException)
            {
                message = "A null reference occurred.";
            }
            else if (exception is InvalidOperationException)
            {
                message = "Invalid operation: " + exception.Message;
            }
            else
            {
                message = exception.Message; // Default system exception message
            }

            var response = new
            {
                StatusCode = statusCode,
                ExceptionType = exception.GetType().Name,
                Message = message
            };

            var json = JsonSerializer.Serialize(response);
            context.Response.StatusCode = statusCode;
            return context.Response.WriteAsync(json);
        }
    }
}