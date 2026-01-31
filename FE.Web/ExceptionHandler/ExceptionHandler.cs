using DB.Domain.Errors;
using Microsoft.AspNetCore.Diagnostics;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Net;

namespace FE.Web.ExceptionHandler
{
    public static class ExceptionHandler
    {
        public const bool NEED_LOG_BODY_MESSAGE = true;

        public static void UseCustomExceptionHandler(this IApplicationBuilder app, WebApplicationBuilder builder)
        {
            if (NEED_LOG_BODY_MESSAGE)
            {
                app.Use(async (context, next) =>
                {
                    context.Request.EnableBuffering(); // เปิดใช้งาน Buffering
                    await next();
                });
            }

            app.UseExceptionHandler(appError =>
            {
                appError.Run(async context =>
                {

                    if (context.Features.Get<IExceptionHandlerFeature>() != null)
                    {
                        var exception = context.Features.Get<IExceptionHandlerFeature>().Error;

                        var caseGuide = Guid.NewGuid();
                        context.Response.ContentType = "application/json";
                        var jsonSerializerSettings = new JsonSerializerSettings
                        {
                            ContractResolver = new CamelCasePropertyNamesContractResolver()
                        };
                        if ((exception as CustomError) != null)
                        {
                            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                            var viewModel = ((CustomError)exception).ToViewModel();
                            await context.Response.WriteAsync(JsonConvert.SerializeObject(viewModel, jsonSerializerSettings));
                        }
                        else
                        {
                            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                            var ex = exception.InnerException != null ? exception.InnerException : exception;
                            var msg = ex.Message;
                            var exo = exception.InnerException != null ? exception.StackTrace : string.Empty;

                            string message = $"ErrorCode : {caseGuide}\n {msg}";
                            var viewModel = new CustomError(message).ToViewModel();
                            await context.Response.WriteAsync(JsonConvert.SerializeObject(viewModel, jsonSerializerSettings));

                        }
                    }
                });
            });
        }
    }
}
