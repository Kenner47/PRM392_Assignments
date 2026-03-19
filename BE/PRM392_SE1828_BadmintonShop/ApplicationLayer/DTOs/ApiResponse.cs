using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace ApplicationLayer.DTOs
{
    public class ApiResponse<T>
    {
        public bool Success { get; init; }
        public ResponseCode Code { get; init; }
        public string Message { get; init; } = string.Empty;
        public T? Data { get; init; }

        private ApiResponse(bool success, ResponseCode code, string message, T? data)
        {
            Success = success;
            Code = code;
            Message = message;
            Data = data;
        }

        public static ApiResponse<T> SuccessResponse(
            T data,
            string message = "Success")
            => new(true, ResponseCode.Success, message, data);

        public static ApiResponse<T> ErrorResponse(
            ResponseCode code,
            string message)
            => new(false, code, message, default);
    }
}
