using SchoolManagementSystem.Core.ApplicationUser;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.TeacherEntities
{
    public class Teacher:BaseEntity
    {
        [Key]
        public Guid TeacherId { get; set; }
        public string EmployeeCode { get; set; }
        public string UserId { get; set; }
        public AppUser User { get; set; }
        public DateTime DateOfJoining { get; set; }
        public Guid DepartmentId { get; set; }
        public TeacherDepartment Department { get; set; }
        public string Designation { get; set; }
        public bool IsActive { get; set; }
        public decimal YearOfExperience { get; set; }
    }
}
