using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Entities.Education
{
    public class Classes:BaseEntity
    {
        [Key]
        public Guid ClassId { get; set; }
        public string ClassName { get; set; }
        public string SectionName { get; set; }
        public string Description { get; set; }
    }
}
