using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Infrastructure.CommonUtilities;
using SchoolManagementSystem.Infrastructure.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Infrastructure.Middlewares
{
    public class PermissionMiddleware
    {
        private readonly RequestDelegate _next;
        public PermissionMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context, SchoolAppDbContext db)
        {

            var endPoints = context.GetEndpoint() as RouteEndpoint;

            if (endPoints?.Metadata?.GetMetadata<IAllowAnonymous>() != null)
            {
                await _next(context);
                return;
            }

            if (endPoints is not RouteEndpoint routeEndpoint)
            {
                await _next(context);
                return;
            }

            var controller = endPoints?.RoutePattern?.Defaults[CommonProperties.controller]?.ToString();
            var action = endPoints?.RoutePattern.Defaults[CommonProperties.action]?.ToString();

            if (string.IsNullOrEmpty(controller) || string.IsNullOrEmpty(action))
            {
                await _next(context);
                return;
            }

            if (controller.Equals(CommonProperties.Auth, StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }

            if (!context.User.Identity?.IsAuthenticated ?? true)
            {
                await _next(context);
                return;
            }
            if (context.User.IsInRole(CommonProperties.SuperAdmin))
            {
                await _next(context);
                return;
            }

            var permissionName = $"{controller}.{action}";

            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var roleIds = await db.UserRoles
                .Where(x => x.UserId == userId)
                .Select(x => x.RoleId)
                .ToListAsync();

            var allowed = await db.RolePermissions
                .AnyAsync(x => roleIds.Contains(x.RoleId)
                   && x.Permission.Name == permissionName);
            if (!allowed)
            {
                context.Response.StatusCode = 403;
                await context.Response.WriteAsync("Permission Denied");
                return;
            }

            await _next(context);

        }
    }
}
