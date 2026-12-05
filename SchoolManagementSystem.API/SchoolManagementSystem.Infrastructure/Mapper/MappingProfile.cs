using AutoMapper;
using SchoolManagementSystem.Core.ApplicationUser;
using SchoolManagementSystem.Core.Entities.Authorization;
using SchoolManagementSystem.Core.Entities.SchoolEntities;
using SchoolManagementSystem.Core.ViewModels;
using SchoolManagementSystem.Core.ViewModels.RoleVMs;
using SchoolManagementSystem.Core.ViewModels.SchoolVMs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Infrastructure.Mapper
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<AppUser,UserViewModel>();
            CreateMap<AddSchoolViewModel,School>();
            CreateMap<AppRole, RolesListViewModel>();
        }
    }
}
