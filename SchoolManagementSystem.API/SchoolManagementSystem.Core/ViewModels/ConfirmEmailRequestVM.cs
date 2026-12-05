using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Core.ViewModels
{
    public class ConfirmEmailRequestVM
    {
        public string Email { get; set; }
        public string OTP { get; set; }
    }
}
