using Microsoft.AspNetCore.Identity;
using SchoolManagementSystem.Core.ApplicationUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.Authorization
{
    public class RolePermission:BaseEntity
    {
        public Guid Id { get; set; }
        public string RoleId { get; set; }      // IdentityRole Id
        public AppRole Role { get; set; }
        public Guid PermissionId { get; set; }
        public Permission Permission { get; set; }
        
    }
}
