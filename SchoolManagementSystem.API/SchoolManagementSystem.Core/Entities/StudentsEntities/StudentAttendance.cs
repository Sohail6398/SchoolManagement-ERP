using SchoolManagementSystem.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.StudentsEntities
{
    public class StudentAttendance:BaseEntity
    {
        [Key]
        public Guid AttendanceId { get; set; }
        public Guid StudentId { get; set; }
        public Students Student { get; set; }
        public DateTime AttendanceDate { get; set; }
        public AttendanceStatus Status { get; set; }
    }
}
