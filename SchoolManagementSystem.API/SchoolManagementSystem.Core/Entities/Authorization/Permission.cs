using SchoolManagementSystem.Core.ApplicationUser;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.Authorization
{
    public class Permission:BaseEntity
    {
        [Key]
        public Guid PermissionId { get; set; }
        public string Name { get; set; }
        public string Module { get; set; }
        public string? Description { get; set; }
        // Informative  
        public string? CreatedById { get; set; }
        public AppUser? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedById { get; set; }
        public AppUser? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
