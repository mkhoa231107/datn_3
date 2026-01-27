using HRMS.Domain.Entities;
using HRMS.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS.API.Middleware
{
    /// <summary>
    /// Audit logging middleware - Automatically logs POST/PUT/DELETE requests
    /// Captures: User, Action, EntityType, Request/Response data, IP Address
    /// </summary>
    public class AuditLogMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuditLogMiddleware> _logger;

        public AuditLogMiddleware(RequestDelegate next, ILogger<AuditLogMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, HRMSDbContext dbContext)
        {
            // Only log POST/PUT/DELETE requests (state-changing operations)
            var shouldLog = context.Request.Method == "POST" ||
                            context.Request.Method == "PUT" ||
                            context.Request.Method == "DELETE";

            if (!shouldLog)
            {
                await _next(context);
                return;
            }

            // Skip audit logging for login endpoint (to avoid logging sensitive data)
            if (context.Request.Path.StartsWithSegments("/api/auth/login"))
            {
                await _next(context);
                return;
            }

            // Capture request body
            var requestBody = await GetRequestBodyAsync(context.Request);

            // Execute the request and capture response
            var originalResponseBodyStream = context.Response.Body;
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            // Capture response body if status is 200-299 (success)
            var responseBodyText = string.Empty;
            if (context.Response.StatusCode >= 200 && context.Response.StatusCode < 300)
            {
                responseBody.Seek(0, SeekOrigin.Begin);
                responseBodyText = await new StreamReader(responseBody).ReadToEndAsync();
                responseBody.Seek(0, SeekOrigin.Begin);
            }

            await responseBody.CopyToAsync(originalResponseBodyStream);

            // Log to database (fire and forget - don't wait)
            _ = Task.Run(async () =>
            {
                try
                {
                    await LogToDatabase(context, dbContext, requestBody, responseBodyText);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to write audit log to database");
                }
            });
        }

        private async Task<string> GetRequestBodyAsync(HttpRequest request)
        {
            request.EnableBuffering();
            var body = await new StreamReader(request.Body).ReadToEndAsync();
            request.Body.Position = 0;
            return body;
        }

        private async Task LogToDatabase(
            HttpContext context,
            HRMSDbContext dbContext,
            string requestBody,
            string responseBody)
        {
            // Extract user ID from JWT claims
            int? userId = null;
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out var parsedUserId))
            {
                userId = parsedUserId;
            }

            // Extract entity type and ID from path (e.g., /api/employees/5)
            var pathSegments = context.Request.Path.Value.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var entityType = pathSegments.Length > 1 ? pathSegments[1] : "Unknown";
            
            int? entityId = null;
            if (pathSegments.Length > 2 && int.TryParse(pathSegments[2], out var parsedEntityId))
            {
                entityId = parsedEntityId;
            }

            // Build action description
            var action = $"{context.Request.Method} {context.Request.Path}";

            // Create audit log entry
            var auditLog = new AuditLog
            {
                UserId = userId,
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                OldValue = context.Request.Method == "PUT" || context.Request.Method == "DELETE" ? "N/A" : "",
                NewValue = requestBody ?? "",
                IpAddress = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown",
                CreatedAt = DateTime.UtcNow
            };

            dbContext.AuditLogs.Add(auditLog);
            await dbContext.SaveChangesAsync();
        }
    }
}
