
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace SmartStore.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred.");

                if (context.Response.HasStarted)
                    throw;

                context.Response.Clear();
                context.Response.ContentType = "application/json";

                var statusCode = ex switch
                {
                    ArgumentException =>
                        StatusCodes.Status400BadRequest,

                    KeyNotFoundException =>
                        StatusCodes.Status404NotFound,

                    InvalidOperationException =>
                        StatusCodes.Status409Conflict,

                    // Existing Inventory SQL errors
                    SqlException sqlEx when sqlEx.Number == 50001 =>
                        StatusCodes.Status400BadRequest,

                    SqlException sqlEx when sqlEx.Number == 50002 =>
                        StatusCodes.Status409Conflict,

                    // POS Checkout SQL errors
                    SqlException sqlEx when sqlEx.Number == 51001 ||
                                            sqlEx.Number == 51002 ||
                                            sqlEx.Number == 51004 ||
                                            sqlEx.Number == 51005 =>
                        StatusCodes.Status400BadRequest,

                    SqlException sqlEx when sqlEx.Number == 51003 =>
                        StatusCodes.Status404NotFound,

                    SqlException sqlEx when sqlEx.Number == 51006 =>
                        StatusCodes.Status409Conflict,

                    // Duplicate records
                    SqlException sqlEx when sqlEx.Number == 2601 ||
                                            sqlEx.Number == 2627 =>
                        StatusCodes.Status409Conflict,

                    _ => StatusCodes.Status500InternalServerError
                };

                context.Response.StatusCode = statusCode;

                var message = ex switch
                {
                    SqlException sqlEx when
                        (sqlEx.Number >= 51001 && sqlEx.Number <= 51006) ||
                        sqlEx.Number == 50001 ||
                        sqlEx.Number == 50002 =>
                        sqlEx.Message,

                    SqlException sqlEx when sqlEx.Number == 2601 ||
                                            sqlEx.Number == 2627 =>
                        "Duplicate record already exists.",

                    _ when statusCode == StatusCodes.Status500InternalServerError =>
                        "An unexpected error occurred. Please try again later.",

                    _ => ex.Message
                };

                var response = new
                {
                    statusCode = statusCode,
                    message = message
                };

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(response));
            }
        }
    }
}
