using BusinessLogicLayer.Commons.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Net;

namespace GuestPresentationLayer.Filters
{
    public class CustomExceptionFilter : IExceptionFilter
    {
        private readonly ITempDataDictionaryFactory _tempDataFactory;

        public CustomExceptionFilter(ITempDataDictionaryFactory tempDataFactory)
        {
            _tempDataFactory = tempDataFactory;
        }

        public void OnException(ExceptionContext context)
        {
            var exception = context.Exception;
            var tempData = _tempDataFactory.GetTempData(context.HttpContext);

            HttpStatusCode statusCode = HttpStatusCode.InternalServerError;
            string message = "An unexpected error occurred.";
            IActionResult result;

            switch (exception)
            {
                case ValidationFailureException validationEx:
                    statusCode = HttpStatusCode.UnprocessableEntity;
                    context.HttpContext.Items["ErrorList"] = validationEx.Errors;
                    message = "Validation failed.";
                    result = new RedirectResult(context.HttpContext.Request.Path);
                    break;

                case DataNotFoundException:
                    statusCode = HttpStatusCode.NotFound;
                    message = exception.Message;
                    result = new RedirectResult("/ErrorPage/Error");
                    break;

                case DataConflictException:
                    statusCode = HttpStatusCode.Conflict;
                    message = exception.Message;
                    result = new RedirectResult(context.HttpContext.Request.Path);
                    break;

                case InvalidDataException:
                    statusCode = HttpStatusCode.BadRequest;
                    message = exception.Message;
                    result = new RedirectResult(context.HttpContext.Request.Path);
                    break;

                default:
                    result = new RedirectResult("/ErrorPage/Error");
                    break;
            }

            tempData["error"] = message;
            context.Result = result;
            context.HttpContext.Response.StatusCode = (int)statusCode;
            context.ExceptionHandled = true;

            Console.WriteLine($"[Exception] {exception.GetType().Name}: {exception.Message}");
        }
    }
}
