using SchoolManagementSystem.Core.ApplicationUser;
using SchoolManagementSystem.Core.Entities.TeacherEntities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities
{
    public class Staff:BaseEntity
    {
        [Key]
        public Guid StaffId { get; set; }
        public string EmployeeCode { get; set; }
        public string Position { get; set; }
        public Guid DepartmentId { get; set; }
        public TeacherDepartment Department { get; set; }
        public DateTime DateOfJoining { get; set; }
        public string UserId { get; set; }
        public AppUser User { get; set; }

    }
}
