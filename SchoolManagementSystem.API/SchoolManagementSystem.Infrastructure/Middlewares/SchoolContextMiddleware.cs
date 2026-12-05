using Microsoft.AspNetCore.Http;
using SchoolManagementSystem.Core.Entities.SchoolEntities;
using SchoolManagementSystem.Infrastructure.CommonUtilities;
using SchoolManagementSystem.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Infrastructure.Middlewares
{
    public class SchoolContextMiddleware
    {
        private readonly RequestDelegate _next;
        public SchoolContextMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context, ISchoolContext schoolContext)
        {
            try
            {
                if(context.User.Identity?.IsAuthenticated == true)
                {
                    var schoolIdClaim = context.User.Claims.FirstOrDefault(c => c.Type == CommonProperties.SchoolId);
                    if (schoolIdClaim != null && Guid.TryParse(schoolIdClaim.Value, out Guid schoolId))
                    {
                        schoolContext.SchoolId = schoolId;
                    }
                }
                await _next(context);
            }
            catch (Exception ex)
            {
                throw ex;
            }   
        }

    }
}
