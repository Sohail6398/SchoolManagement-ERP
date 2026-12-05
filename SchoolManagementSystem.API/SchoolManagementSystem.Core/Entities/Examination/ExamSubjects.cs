using SchoolManagementSystem.Core.Entities.Education;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace SchoolManagementSystem.Core.Entities.Examination
{
    public class ExamSubjects:BaseEntity
    {
        [Key]
        public Guid ExamSujectId { get; set; }
        public Guid ExamId { get; set; }
        public Examination Exam { get; set; }
        public Guid SubjectId { get; set; }
        public Subjects Subject { get; set; }
        public DateTime ExamDate { get; set; }
        public decimal MaximumMarks { get; set; }
        public decimal MinimumMarks { get; set; }


    }
}
