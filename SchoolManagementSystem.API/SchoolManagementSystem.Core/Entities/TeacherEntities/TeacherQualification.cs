using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.TeacherEntities
{
    public class TeacherQualification:BaseEntity
    {
        [Key]
        public Guid QualificationId { get; set; }
        public string QualificationName { get; set; }
        public Guid TeacherId { get; set; }
        public Teacher Teacher { get; set; }
        public string UniversityName { get; set; }
        public string CollageName { get; set; }
        public string Specialization { get; set; }
        public decimal Percentage { get; set; }
        public DateTime PassingYear { get; set; }
        public bool IsHighestQualification { get; set; }
    }
}
