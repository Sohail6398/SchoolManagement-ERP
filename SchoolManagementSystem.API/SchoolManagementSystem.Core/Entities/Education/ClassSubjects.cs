using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.Education
{
    public class ClassSubjects:BaseEntity
    {
        [Key]
        public Guid ClassSubjectId { get; set; }
        public Guid ClassId { get; set; }
        public Classes Class { get; set; }
        public Guid SubjectId { get; set; }
        public Subjects Subject { get; set; }
    }
}
