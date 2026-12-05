using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.DependencyInjection;
using SchoolManagementSystem.Core.Entities.Authorization;
using SchoolManagementSystem.Infrastructure.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace SchoolManagementSystem.Infrastructure.Seeder
{
    public class PermissionSeeder
    {
        public static void SeedPermissions(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<SchoolAppDbContext>();

            var existingPermissions = db.Permissions
            .Select(p => p.Name)
            .ToHashSet();

            var assemblies = AppDomain.CurrentDomain.GetAssemblies();

            var controllers = assemblies
                .SelectMany(a =>
                {
                    try
                    {
                        return a.GetTypes();
                    }
                    catch (ReflectionTypeLoadException ex)
                    {
                        return ex.Types.Where(t => t != null)!;
                    }
                    catch
                    {
                        return Enumerable.Empty<Type>();
                    }
                })
                .Where(t => t.IsSubclassOf(typeof(ControllerBase)) && !t.IsAbstract);

            var newPermissions = new List<Permission>();

            foreach (var controller in controllers)
            {
                var controllerName = controller.Name.Replace("Controller", "");

                var actions = controller.GetMethods()
                    .Where(m =>
                        !m.IsSpecialName &&                          // skip getters/setters
                        m.GetCustomAttributes(typeof(HttpMethodAttribute), true).Any()
                    );

                foreach (var action in actions)
                {
                    var permissionName = $"{controllerName}.{action.Name}";

                    if (!existingPermissions.Contains(permissionName))
                    {
                        newPermissions.Add(new Permission
                        {
                            Name = permissionName,
                            Module = controllerName
                        });

                        existingPermissions.Add(permissionName);
                    }
                }
            }
            if (newPermissions.Any())
        {
            db.Permissions.AddRange(newPermissions);
            db.SaveChanges();
        }
        }
    }
}
