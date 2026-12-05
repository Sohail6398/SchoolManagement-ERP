using SchoolManagementSystem.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.Examination
{
    public class Examination:BaseEntity
    {
        [Key]
        public Guid ExamId { get; set; }
        public string ExamName { get; set; }
        public Guid ExamTypeId { get; set; }
        public ExamType ExamType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ExamStatus ExamStatus { get; set; }
        public string Description { get; set; }
        public string AccadmicYear { get; set; }
    }
}
