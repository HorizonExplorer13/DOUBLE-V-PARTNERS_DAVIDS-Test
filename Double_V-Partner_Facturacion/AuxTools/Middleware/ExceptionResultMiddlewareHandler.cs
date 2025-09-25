using Double_V_Partner_Facturacion.AuxTools.ResultTool;
using System;
using System.Net;

namespace Double_V_Partner_Facturacion.AuxTools.Middleware
{
    public class ExceptionResultMiddlewareHandler
    {
        private readonly RequestDelegate next;

        public ExceptionResultMiddlewareHandler(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            switch (ex)
            {
                case ConflictException:
                    context.Response.StatusCode = StatusCodes.Status409Conflict;
                    break;
                case NotFoundException:
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    break;
                case BadRequestException:
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    break;
                case ForbiddenException:
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    break;
                case UnAuthorizedException:
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    break;
                default:
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    break;
            }

            
            var errorResponse = new
            {
                message = ex.Message
            };

            
            return  context.Response.WriteAsJsonAsync(errorResponse);
        }
    }
}
