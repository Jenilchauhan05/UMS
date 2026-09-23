using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using UMS.Common;

namespace UMS.Filters
{
    public class ResponseWrapperFilter : IAsyncResultFilter
    {
        public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
            if (context.Result is ObjectResult objectResult)
            {
                if (!IsAlreadyApiResponse(objectResult.Value))
                {
                    var statusCode = objectResult.StatusCode ?? StatusCodes.Status200OK;
                    var isSuccess = statusCode < 400;

                    if (isSuccess)
                    {
                        objectResult.Value = new ApiResponse<object>
                        {
                            Success = true,
                            Message = "Request successful.",
                            Data = objectResult.Value,
                            Errors = null
                        };
                    }
                    else
                    {
                        objectResult.Value = new ApiResponse<object>
                        {
                            Success = false,
                            Message = "Request failed.",
                            Data = null,
                            Errors = objectResult.Value
                        };
                    }
                }
            }
            else if (context.Result is StatusCodeResult statusCodeResult)
            {
                var statusCode = statusCodeResult.StatusCode;
                var isSuccess = statusCode < 400;
                string message;

                if (statusCode == StatusCodes.Status404NotFound)
                {
                    message = "Resource not found.";
                }
                else if (isSuccess)
                {
                    message = "Request successful.";
                }
                else
                {
                    message = "Request failed.";
                }

                var response = new ApiResponse<object>
                {
                    Success = isSuccess,
                    Message = message,
                    Data = null,
                    Errors = null
                };

                context.Result = new ObjectResult(response)
                {
                    StatusCode = statusCode == StatusCodes.Status204NoContent ? StatusCodes.Status200OK : statusCode
                };
            }

            await next();
        }

        private static bool IsAlreadyApiResponse(object? value)
        {
            if (value == null)
            {
                return false;
            }

            var type = value.GetType();
            return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ApiResponse<>);
        }
    }
}
