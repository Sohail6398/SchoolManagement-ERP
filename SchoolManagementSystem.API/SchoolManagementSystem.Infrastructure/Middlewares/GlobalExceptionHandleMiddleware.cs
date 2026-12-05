using Microsoft.AspNetCore.Http;
using SchoolManagementSystem.Infrastructure.Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Infrastructure.Middlewares
{
    public class GlobalExceptionHandleMiddleware
    {
        private readonly RequestDelegate request;
        public GlobalExceptionHandleMiddleware(RequestDelegate _request)
        {
            this.request = _request;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await request.Invoke(context);
            }
            catch (Exception ex)
            {
               await HandleGlobalExceptionAsync(context, ex);
            }
        }

        public async Task HandleGlobalExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var statusCode = HttpStatusCode.InternalServerError;
            var message = "Something went wrong. Please try later.";

            switch (exception)
            {
                case UnauthorizedAccessException:
                    statusCode = HttpStatusCode.Unauthorized;
                    message = "Unauthorized access.";
                    break;

                case KeyNotFoundException:
                    statusCode = HttpStatusCode.NotFound;
                    message = exception.Message;
                    break;

                case ArgumentException:
                    statusCode = HttpStatusCode.BadRequest;
                    message = exception.Message;
                    break;

                default:
                    message = exception.Message;
                    break;
            }

            context.Response.StatusCode = (int)statusCode;

            var errorResponse = new
            {
                statusCode = context.Response.StatusCode,
                error = message
            };
            var jsonResponse = JsonSerializer.Serialize(errorResponse);

            LogWriter.WriteLog(exception.ToString(), 2);

            await context.Response.WriteAsync(jsonResponse);
        }
    }
}
