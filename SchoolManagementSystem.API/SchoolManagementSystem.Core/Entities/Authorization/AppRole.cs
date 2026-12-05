using Microsoft.AspNetCore.Identity;
using SchoolManagementSystem.Core.ApplicationUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.Authorization
{
    public class AppRole: IdentityRole
    {
        public Guid? SchoolId { get; set; }   // null for SuperAdmin roles
        public bool IsSystemRole { get; set; } 
        public string? CreatedById { get; set; }
        public AppUser? CreatedBy { get; set; }
        public string? UpdatedById { get; set; }
        public AppUser? UpdatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }  
    }
}
