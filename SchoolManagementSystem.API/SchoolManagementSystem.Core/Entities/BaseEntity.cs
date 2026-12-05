using SchoolManagementSystem.Core.ApplicationUser;
using SchoolManagementSystem.Core.Entities.SchoolEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities
{
    public class BaseEntity: ISchoolContext
    {
        public Guid SchoolId { get; set; }
        public string CreatedById { get; set; }
        public AppUser CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? UpdatedById { get; set; }
        public AppUser ?UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
