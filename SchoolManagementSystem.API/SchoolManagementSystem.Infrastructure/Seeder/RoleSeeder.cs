using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using SchoolManagementSystem.Core.Entities.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Infrastructure.Seeder
{
    public class RoleSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();

            const string principalRole = "Principal";

            // 1. Create the Custom AppRole entry if it does not exist in the database yet
            if (!await roleManager.RoleExistsAsync(principalRole))
            {
                var roleEntity = new AppRole
                {
                    Name = principalRole,
                    NormalizedName = principalRole.ToUpper(),
                    IsSystemRole = false,
                    SchoolId = null, 
                    CreatedDate = DateTime.UtcNow
                };

                await roleManager.CreateAsync(roleEntity);
            }
        }
    }
}
