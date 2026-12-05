using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.Examination
{
    public class ExamType:BaseEntity
    {
        [Key]
        public Guid ExamTypeId { get; set; }
        public string ExamTypeName { get; set; }
        public string? Description { get; set; }
    }
}
