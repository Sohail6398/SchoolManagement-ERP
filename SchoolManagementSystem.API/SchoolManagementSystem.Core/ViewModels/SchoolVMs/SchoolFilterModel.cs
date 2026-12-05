using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.ViewModels.SchoolVMs
{
    public class SchoolFilterModel
    {
        public bool? IsApproved { get; set; }
        public bool? IsEmailConfirmed { get; set; }
        public bool? IsActive { get; set; }
        public string? SchoolName { get; set; }
        public string? SchoolType { get; set; }
        public string? SchoolCategory { get; set; }
        public DateTime? CreatedDateFrom { get; set; }
        public DateTime? CreatedDateTo { get; set; }
    }
}
