using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.TeacherEntities
{
    public class TeacherDepartment:BaseEntity
    {
        [Key]
        public Guid DepartmentId { get; set; }
        public string DepartmentName { get; set; }
    }
}
