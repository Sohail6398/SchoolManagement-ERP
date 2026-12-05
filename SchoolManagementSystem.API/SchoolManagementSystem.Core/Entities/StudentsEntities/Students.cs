using SchoolManagementSystem.Core.ApplicationUser;
using SchoolManagementSystem.Core.Entities.Education;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.StudentsEntities
{
    public class Students:BaseEntity
    {
        [Key]
        public Guid StudentId { get; set; }
        public string AdmissionNo { get; set; }
        public DateTime AdmissionDate { get; set; }
        public string UserId { get; set; }
        public AppUser User { get; set; }
        public string FullName { get; set; }
        public Guid ClassId { get; set; }
        public Classes Class { get; set; }
        public string RollNo { get; set; }
        public string MotherName { get; set; }
        public string FatherName { get; set; }
        public string FatherContactNUmber { get; set; }
        public string MotherContactNumber { get; set; }
        public string FatherEmailId { get; set; }
        public string MotherEmailId { get; set; }
        public string FatherAadharNumber { get; set; }
        public string MotherAadharNumber { get; set; }
        public string FatherOccupation { get; set; }
        public string MotherOccupation { get; set; }
        public ICollection<StudentAttendance> Attendances { get; set; }
    }
}
