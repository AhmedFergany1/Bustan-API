using Bustan.Application.Common.Bases;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Common.Extensions;
using Bustan.Application.Resources;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Net;
using System.Text.Json;
using ValidationException = FluentValidation.ValidationException;

namespace Bustan.API.Middlewares
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IStringLocalizer<SharedResources> _localizer;

        public ErrorHandlerMiddleware(
            RequestDelegate next,
            IStringLocalizer<SharedResources> localizer)
        {
            _next = next;
            _localizer = localizer;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception error)
            {
                var response = context.Response;
                response.ContentType = "application/json";
                var responseModel = new Response<string>() { Succeeded = false };
               
                //TODO:: cover all validation errors
                switch (error)
                {
                    case UnauthorizedAccessException e:
                        responseModel.Message = _localizer[e.Message];
                        responseModel.StatusCode = HttpStatusCode.Unauthorized;
                        response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        break;

                    case ValidationException e:
                        responseModel.Message = _localizer[SharedResourceKeys.ValidationFailed];
                        responseModel.Errors = e.Errors.ToErrorDictionary();
                        responseModel.StatusCode = HttpStatusCode.UnprocessableEntity;
                        response.StatusCode = (int)HttpStatusCode.UnprocessableEntity;
                        break;

                    case ConflictException e:
                        responseModel.Message = _localizer[e.Message];
                        responseModel.Errors = null;
                        responseModel.StatusCode = HttpStatusCode.Conflict;
                        response.StatusCode = (int)HttpStatusCode.Conflict;
                        break;

                    case NotFoundException e:
                        var message = e.Key != null
                            ? _localizer[SharedResourceKeys.NotFoundExWithKey,
                                e.EntityName, e.Key]
                            : _localizer[SharedResourceKeys.NotFoundEx, e.EntityName];

                        responseModel.Message = message;
                        responseModel.StatusCode = HttpStatusCode.NotFound;
                        response.StatusCode = (int)HttpStatusCode.NotFound;
                        break;

                    case BadRequestException e:
                        responseModel.Message = _localizer[e.MessageKey, e.Args];
                        responseModel.StatusCode = HttpStatusCode.BadRequest;
                        response.StatusCode = (int)HttpStatusCode.BadRequest;
                        break;

                    case InsufficientStockException e:

                        responseModel.Message =_localizer[SharedResourceKeys
                            .InsufficientStock,
                                e.ProductName,
                                e.Available,
                                e.Requested
                            ];
                        responseModel.StatusCode = HttpStatusCode.Conflict;
                        response.StatusCode = (int)HttpStatusCode.Conflict;
                        break;

                    case PriceChangedException e:

                        responseModel.Message =_localizer[SharedResourceKeys
                            .PriceChanged,
                                e.ProductName,
                                e.OldPrice.ToString("0.00"),
                                e.NewPrice.ToString("0.00")
                            ];
                        responseModel.StatusCode = HttpStatusCode.Conflict;
                        response.StatusCode = (int)HttpStatusCode.Conflict;
                        break;

                    case ForbiddenException e:
                        responseModel.Message = _localizer[e.Message];
                        responseModel.StatusCode = HttpStatusCode.Forbidden;
                        response.StatusCode = (int)HttpStatusCode.Forbidden;
                        break;

                    case DbUpdateException e when (e.InnerException?.Message.Contains("FK") == true):
                        responseModel.Message = _localizer[SharedResourceKeys.ParentHasChildrenDB];
                        responseModel.StatusCode = HttpStatusCode.BadRequest;
                        response.StatusCode = 409;
                        break;

                    case KeyNotFoundException e:
                        responseModel.Message = e.Message;
                        responseModel.StatusCode = HttpStatusCode.NotFound;
                        response.StatusCode = (int)HttpStatusCode.NotFound;
                        break;

                    case Exception e:
                        if (e.GetType().ToString() == "ApiException")
                        {
                            responseModel.Message += e.Message;
                            responseModel.Message += e.InnerException == null ? "" : "\n" + e.InnerException.Message;
                            responseModel.StatusCode = HttpStatusCode.BadRequest;
                            response.StatusCode = (int)HttpStatusCode.BadRequest;
                        }
                        responseModel.Message = e.Message;
                        responseModel.Message += e.InnerException == null ? "" : "\n" + e.InnerException.Message;

                        responseModel.StatusCode = HttpStatusCode.InternalServerError;
                        response.StatusCode = (int)HttpStatusCode.InternalServerError;
                        break;

                    default:
                        responseModel.Message = error.Message;
                        responseModel.StatusCode = HttpStatusCode.InternalServerError;
                        response.StatusCode = (int)HttpStatusCode.InternalServerError;
                        break;
                }
                var result = JsonSerializer.Serialize(responseModel);

                await response.WriteAsync(result);
            }
        }
    }
}
