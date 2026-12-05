using SchoolManagementSystem.Core.ApplicationUser;
using SchoolManagementSystem.Core.Entities.Education;
using SchoolManagementSystem.Core.Entities.StudentsEntities;
using SchoolManagementSystem.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.Examination
{
    public class StudentResult:BaseEntity
    {
        [Key]
        public Guid StudentResultId { get; set; }
        public Guid ExamId { get; set; }
        public Examination Exam { get; set; }
        public  Guid SubjectId { get; set; }
        public Subjects Subject { get; set; }
        public decimal ObtainedMarks { get; set; }
        public bool IsPassed { get; set; }
        public string Remarks { get; set; }
        public string EvaluatedByUserId { get; set; }
        public AppUser EvaluatedBy { get; set; }
        public Guid StudentId { get; set; }
        public Students Student { get; set; }
        public ResultStatus ResultStatus { get; set; }
        public decimal MarksObtained { get; set; }
        public string Grade { get; set; }
    }
}
