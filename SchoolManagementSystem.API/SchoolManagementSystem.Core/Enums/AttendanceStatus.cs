using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.Enums
{
    public enum AttendanceStatus
    {
        Present =1,
        Absent = 2,
        Leave = 3,
    }

    public enum ExamStatus
    {
        Scheduled = 1,
        Ongoining = 2,
        Completed = 3,
        Cancelled = 4,
    }

    public enum ResultStatus
    {
        Passed = 1,
        Failed = 2,
        Absent = 3,
    }
}
