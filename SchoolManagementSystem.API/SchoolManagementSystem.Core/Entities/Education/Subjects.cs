using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.Education
{
    public class Subjects:BaseEntity
    {
        [Key]
        public Guid SubjectId { get; set; }
        public string SubjectName { get; set; }
        public string SubjectCode { get; set; }
        public  Guid ClassId { get; set; }
        public Classes Class { get; set; }
        public string IsActive { get; set; }
    }
}
