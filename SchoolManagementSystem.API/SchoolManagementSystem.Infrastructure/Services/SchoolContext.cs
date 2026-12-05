using SchoolManagementSystem.Core.Entities.SchoolEntities;
using SchoolManagementSystem.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Infrastructure.Services
{
    public class SchoolContext : ISchoolContext
    {
        public Guid SchoolId { get ; set; }
    }
}
