

namespace Bustan.Application.Common.Bases
{
    public class ResponseHandler
    {
        public ResponseHandler()
        {
        }
        public Response<T> Deleted<T>(string? message = null)
        {
            return new Response<T>()
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Succeeded = true,
                Message = message ?? "Deleted Successfully"
            };
        }
        public Response<T> Success<T>(T entity, string? message = null, object? Meta = null)
        {
            return new Response<T>()
            {
                Data = entity,
                StatusCode = System.Net.HttpStatusCode.OK,
                Succeeded = true,
                Message = message ?? "Operation Successfully",
                Meta = Meta
            };
        }
        public Response<T> Unauthorized<T>(string? message = null)
        {
            return new Response<T>()
            {
                StatusCode = System.Net.HttpStatusCode.Unauthorized,
                Succeeded = true,
                Message = message ?? "Unauthorized"
            };
        }
        public Response<T> BadRequest<T>(string? message = null)
        {
            return new Response<T>()
            {
                StatusCode = System.Net.HttpStatusCode.BadRequest,
                Succeeded = false,
                Message = message ?? "Bad Request"
            };
        }
        public Response<T> Fail<T>(string? message = null)
        {
            return new Response<T>()
            {
                StatusCode = System.Net.HttpStatusCode.InternalServerError,
                Succeeded = false,
                Message = message ?? "Failed Request"
            };
        }

        public Response<T> UnprocessableEntity<T>(string? message = null)
        {
            return new Response<T>()
            {
                StatusCode = System.Net.HttpStatusCode.UnprocessableEntity,
                Succeeded = false,
                Message = message ?? "Unprocessable Entity"
            };
        }


        public Response<T> NotFound<T>(string? message = null)
        {
            return new Response<T>()
            {
                StatusCode = System.Net.HttpStatusCode.NotFound,
                Succeeded = false,
                Message = message ?? "Resource Not Found"
            };
        }

        public Response<T> Created<T>(T entity, string? message = null, object ? Meta = null)
        {
            return new Response<T>()
            {
                Data = entity,
                StatusCode = System.Net.HttpStatusCode.Created,
                Succeeded = true,
                Message = message ?? "Resource Created Successfully",
                Meta = Meta
            };
        }
    }
}
