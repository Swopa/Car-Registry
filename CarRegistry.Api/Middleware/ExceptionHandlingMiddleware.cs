using FluentValidation;
using System.Net;
using System.Text.Json;

namespace CarRegistry.Api.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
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

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        { 
            context.Response.ContentType = "application/json";
            var response = context.Response;

            object errorResponse;

            switch (exception)
            { 
                case ValidationException validationException:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    var validationErrors = validationException.Errors.GroupBy(e => e.PropertyName, e => e.ErrorMessage).ToDictionary(failureGroup => failureGroup.Key, failureGroup => failureGroup.ToArray());
                    errorResponse = new { Success = false, Errors = validationErrors };
                    break;
                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    errorResponse = new
                    {
                        Success = false,
                        Message = "An unexpected error occured."
                    };
                    break;
            }
            var result = JsonSerializer.Serialize(errorResponse);
            await context.Response.WriteAsync(result);
        }
    }
}
