using System.Net;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NZwalks.api.Middlewares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly ILogger<ExceptionHandlerMiddleware> logger;
        private readonly RequestDelegate next;

        public ExceptionHandlerMiddleware(ILogger<ExceptionHandlerMiddleware> logger, RequestDelegate next)
        {
            this.logger = logger;
            this.next = next;
        }

       public async Task InvokeAsync(HttpContext httpcontext)
        {
            try
            {

             await next(httpcontext);

            }
            catch (Exception ex)
            {
                var errorid = Guid.NewGuid();
                // log the exception
                logger.LogError(ex,$"{errorid} : {ex.Message}");

                // return cusom error response

                httpcontext.Response.StatusCode=(int) HttpStatusCode.InternalServerError;
                httpcontext.Response.ContentType= "application/json";


                var error = new
                {
                    Id = errorid,
                    ErrorMessage ="Someting went wrong! We Are looking into resolving this."

                };
            await httpcontext.Response.WriteAsJsonAsync(error);
               
            }
        }
    }
}
