using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using SchoolManagementSystem.Core.ApplicationUser;
using SchoolManagementSystem.Core.Entities.Authorization;
using SchoolManagementSystem.Infrastructure.CommonUtilities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Infrastructure.Seeder
{
    public class SuperAdminSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();

            string superAdminRole = CommonProperties.SuperAdmin;
            string SohilPassword = "Sohil@1234";
            string VishnuPassword = "Vishnu@1234";

            // 1️ Create Role if not exists
            if (!await roleManager.RoleExistsAsync(superAdminRole))
            {
                await roleManager.CreateAsync(new AppRole
                {
                    Name = CommonProperties.SuperAdmin,
                    NormalizedName = CommonProperties.SuperAdmin.ToUpper(),
                    IsSystemRole = true,
                    CreatedDate = DateTime.UtcNow,
                });
            }

            var superAdmins = new List<AppUser>
            {
                new AppUser
                {
                    UserName = "SQAdmin6398",
                    Email = "sohil@school.com",
                    EmailConfirmed = true,
                    PhoneNumber = "6398435886",
                    FullName = "Sohail Qureshi",
                    Address = "Kosi Kalan",
                    Gender = "Male",
                    FatherName = "Islam",
                    AadharNumber = "12345678999",
                    DateOfBirth = DateTime.ParseExact("26/08/2005", "dd/MM/yyyy", CultureInfo.InvariantCulture),
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                },

                new AppUser
                {
                    UserName = "VTAdmin",
                    Email = "tvishnu806@gmail.com",
                    EmailConfirmed = true,
                    PhoneNumber = "9548886057",
                    FullName = "Vishnu Thakur",
                    Address = "Kosi Kalan",
                    Gender = "Male",
                    FatherName = "Dhyan Pal Thakur",
                    AadharNumber = "98765432100",
                    DateOfBirth = DateTime.ParseExact("03/06/2006", "dd/MM/yyyy", CultureInfo.InvariantCulture),
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,

                }

            };

            foreach (var admin in superAdmins)
            {
                var existingUser = await userManager.FindByEmailAsync(admin.Email!);

                if (existingUser == null)
                {
                    if(admin.FullName == "Sohail Qureshi")
                    {
                        var createUser = await userManager.CreateAsync(admin, SohilPassword);

                        if (createUser.Succeeded)
                        {
                            await userManager.AddToRoleAsync(admin, superAdminRole);
                        }
                    }
                    else
                    {
                        var createUser = await userManager.CreateAsync(admin, VishnuPassword);

                        if (createUser.Succeeded)
                        {
                            await userManager.AddToRoleAsync(admin, superAdminRole);
                        }
                    }
                    
                }
                else
                {
                    if (!await userManager.IsInRoleAsync(existingUser, superAdminRole))
                    {
                        await userManager.AddToRoleAsync(existingUser, superAdminRole);
                    }
                }
            }
        }
    }
}
