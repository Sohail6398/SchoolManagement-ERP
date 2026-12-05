using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.Interfaces;
using SchoolManagementSystem.Core.ApplicationUser;
using SchoolManagementSystem.Core.Entities.Authorization;
using SchoolManagementSystem.Core.Entities.SchoolEntities;
using SchoolManagementSystem.Core.ViewModels.Responses;
using SchoolManagementSystem.Core.ViewModels.SchoolVMs;
using SchoolManagementSystem.Infrastructure.CommonUtilities;
using SchoolManagementSystem.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Application.Services
{
    public class SchoolService : ISchoolService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IFileUploadService _fileUploadService;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        public SchoolService(IUnitOfWork unitOfWork, IMapper mapper,
            IFileUploadService fileUploadService, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
        {
            this._unitOfWork = unitOfWork;
            this._mapper = mapper;
            this._fileUploadService = fileUploadService;
            this._userManager = userManager;
            this._roleManager = roleManager;
        }

        public async Task<ServiceResponse<bool>> RegisterSchool(AddSchoolViewModel model)
        {
            var response = new ServiceResponse<bool>();
            if (model == null)
            {
                response.StatusCode = 400;
                response.IsSuccess = false;
                response.Message = "Invalid school data.";
                return response;
            }
            var existingSchool = _unitOfWork.Repository<School>()
                    .Query()
                    .FirstOrDefault(x => x.SchoolName == model.SchoolName);
            if (existingSchool != null)
            {
                response.StatusCode = 409;
                response.IsSuccess = false;
                response.Message = "School with the same name already exists.";
                return response;
            }
            var schoolByEmail = await _unitOfWork.Repository<School>().Query().FirstOrDefaultAsync(s => s.Email == model.Email);
            if (schoolByEmail != null)
            {
                response.StatusCode = 409;
                response.IsSuccess = false;
                response.Message = "School email address is already exists.";
                return response;
            }
            string schoologoUrl = await _fileUploadService.UploadAsync(model.SchoolLogo, CommonProperties.SchoolLogoFolder);
            var newSchool = new School
            {
                SchoolName = model.SchoolName,
                AddressLine1 = model.AddressLine1,
                AddressLine2 = model.AddressLine2,
                City = model.City,
                State = model.State,
                PostalCode = model.PostalCode,
                Country = model.Country,
                PhoneNumber = model.PhoneNumber,
                FaxNumber = model.FaxNumber,
                AlternatePhoneNumber = model.AlternatePhoneNumber,
                Email = model.Email,
                SchoolType = model.SchoolType,
                SchoolNumber = model.SchoolNumber,
                RegistrationNumber = model.RegistrationNumber,
                EducationBoard = model.EducationBoard,
                // SchoolLogo handling to be implemented
                SchoolLogoUrl = schoologoUrl,
                SchoolCategory = model.SchoolCategory,
                EstablishedDate = model.EstablishedDate,
                CreatedDate = DateTime.UtcNow,
                GSTNumber = model.GSTNumber,
                PANNumber = model.PANNumber,
                IsDeleted = false,
                IsActive = false,
                IsApproved = false,
                IsEmailConfirmed = false,
            };
            var schoolResult = await _unitOfWork.Repository<School>().AddAsync(newSchool);
            foreach (var doc in model.SchoolDocuments)
            {
                string documentUrl = await _fileUploadService.UploadAsync(doc.DocumentFile, CommonProperties.SchoolDocumentFolder, schoolResult.SchoolId);
                var schoolDocument = new SchoolDocuments
                {
                    SchoolId = schoolResult.SchoolId,
                    DocumentName = doc.DocumentName,
                    DocumentType = doc.DocumentType,
                    DocumentUrl = documentUrl,
                    UploadedDate = DateTime.UtcNow
                };
                await _unitOfWork.Repository<SchoolDocuments>().AddAsync(schoolDocument);
            }
            await _unitOfWork.SaveChangesAsync();

            // update the response.
            response.IsSuccess = true;
            response.StatusCode = 201;
            response.Message = "School is registered successfully.";
            response.Data = true;
            return response;
        }

        public async Task<ServiceResponse<School>> ConfirmEmailOtpAsync(string email, string otp)
        {
            var response = new ServiceResponse<School>();
            var schoolData = await _unitOfWork.Repository<School>().Query().FirstOrDefaultAsync(s => s.Email == email);
            if (schoolData == null)
            {
                response.IsSuccess = false;
                response.Message = "Invalid Email Address";
                response.StatusCode = StatusCodes.Status404NotFound;
                return response;
            }
            var record = _unitOfWork.Repository<EmailVerification>()
                            .Query()
                            .FirstOrDefault(x => x.Email == email && x.OTP == otp);

            if (record == null || record.Expiry < DateTime.UtcNow)
            {
                response.IsSuccess = false;
                response.StatusCode = 400;
                response.Message = "Invalid or expired OTP.";
                return response;
            }

            // Mark email as confirmed
            schoolData.IsEmailConfirmed = true;
            await _unitOfWork.SaveChangesAsync();

            response.IsSuccess = true;
            response.StatusCode = 200;
            response.Message = "Email verified successfully.";
            response.Data = schoolData;
            return response;
        }

        public async Task<ServiceResponse<List<SchoolListViewModel>>> GetSchoolsAsync(SchoolFilterModel filter)
        {
            var response = new ServiceResponse<List<SchoolListViewModel>>();

            try
            {
                var query = _unitOfWork.Repository<School>().Query().Where(s => !s.IsDeleted);

                // Apply filters dynamically
                if (filter.IsApproved.HasValue)
                {
                    query = query.Where(s => s.IsApproved == filter.IsApproved.Value);
                }
                if (filter.IsEmailConfirmed.HasValue)
                {
                    query = query.Where(s => s.IsEmailConfirmed == filter.IsEmailConfirmed.Value);
                }
                if (filter.IsActive.HasValue)
                {
                    query = query.Where(s => s.IsActive == filter.IsActive.Value);
                }
                if (!string.IsNullOrEmpty(filter.SchoolName))
                {
                    query = query.Where(s => s.SchoolName.Contains(filter.SchoolName));
                }
                if (!string.IsNullOrEmpty(filter.SchoolType))
                {
                    query = query.Where(s => s.SchoolType == filter.SchoolType);
                }
                if (!string.IsNullOrEmpty(filter.SchoolCategory))
                {
                    query = query.Where(s => s.SchoolCategory == filter.SchoolCategory);
                }
                if (filter.CreatedDateFrom.HasValue)
                {
                    query = query.Where(s => s.CreatedDate >= filter.CreatedDateFrom.Value);
                }
                if (filter.CreatedDateTo.HasValue)
                {
                    query = query.Where(s => s.CreatedDate <= filter.CreatedDateTo.Value);
                }

                var schools = await query
                    .Select(s => new SchoolListViewModel
                    {
                        SchoolId = s.SchoolId,
                        SchoolName = s.SchoolName,
                        Email = s.Email,
                        PhoneNumber = s.PhoneNumber,
                        AlternatePhoneNumber = s.AlternatePhoneNumber,
                        City = s.City,
                        State = s.State,
                        Country = s.Country,
                        SchoolType = s.SchoolType,
                        SchoolCategory = s.SchoolCategory,
                        EducationBoard = s.EducationBoard,
                        RegistrationNumber = s.RegistrationNumber,
                        SchoolNumber = s.SchoolNumber,
                        GSTNumber = s.GSTNumber,
                        PANNumber = s.PANNumber,
                        SchoolLogoUrl = s.SchoolLogoUrl,
                        IsApproved = s.IsApproved,
                        IsEmailConfirmed = s.IsEmailConfirmed,
                        IsActive = s.IsActive,
                        EstablishedDate = s.EstablishedDate,
                        CreatedDate = s.CreatedDate,
                        ApprovedDate = s.AprovedDate,
                        UpdatedDate = s.UpdatedDate,
                        IsSchoolAdminCreated = s.IsSchoolAdminCreated
                    })
                    .OrderByDescending(s => s.SchoolName)
                    .ToListAsync();
                response.Data = schools;
                response.IsSuccess = true;
                response.StatusCode = 200;
                response.Message = "Schools retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Data = null;
                response.IsSuccess = false;
                response.StatusCode = 500;
                response.Message = $"Error retrieving schools: {ex.Message}";
            }

            return response;
        }

        public async Task<ServiceResponse<SchoolAdminInvitationResponse>> InviteSchoolAdmin(Guid schoolId, Guid createdById, string tokenHash)
        {
            var response = new ServiceResponse<SchoolAdminInvitationResponse>();

            // Check if the school exists
            var school = await _unitOfWork.Repository<School>().Query().FirstOrDefaultAsync(s => s.SchoolId == schoolId);
            if (school == null)
            {
                response.IsSuccess = false;
                response.StatusCode = 404;
                response.Message = "School not found.";
                return response;
            }

            // Create a new invitation record
            var invitation = new SchoolAdminInvitations
            {
                Id = Guid.NewGuid(),
                SchoolId = schoolId,
                TokenHash = tokenHash,
                ExpiresAt = DateTime.UtcNow.AddDays(2),
                IsUsed = false,
                CreatedBy = createdById,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<SchoolAdminInvitations>().AddAsync(invitation);
            await _unitOfWork.SaveChangesAsync();

            response.IsSuccess = true;
            response.StatusCode = 200;
            response.Message = "Invitation created successfully.";

            // Return the school name back to the controller so it can format the email cleanly
            response.Data = new SchoolAdminInvitationResponse
            {
                Email = school.Email,
                SchoolName = school.SchoolName
            };
            return response;
        }

        public async Task<ServiceResponse<string>> CompletePrincipalRegistration(RegisterPrincipalViewModel model)
        {
            var response = new ServiceResponse<string>();

            // 1. Hash incoming plaintext token to match db record
            string tokenHash;
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(model.Token));
                tokenHash = Convert.ToHexString(bytes).ToLower();
            }

            // 2. Fetch and Validate invitation state details
            var invitation = await _unitOfWork.Repository<SchoolAdminInvitations>()
                .Query()
                .FirstOrDefaultAsync(i => i.TokenHash == tokenHash);

            if (invitation == null)
            {
                response.IsSuccess = false;
                response.StatusCode = 404;
                response.Message = "Invitation link is completely invalid.";
                return response;
            }

            if (invitation.IsUsed)
            {
                response.IsSuccess = false;
                response.StatusCode = 400;
                response.Message = "This invitation has already been used to set up an account.";
                return response;
            }

            if (invitation.ExpiresAt < DateTime.UtcNow)
            {
                response.IsSuccess = false;
                response.StatusCode = 400;
                response.Message = "This invitation link has expired. Please ask your administrator for a new one.";
                return response;
            }

            // Double-check if the school actually exists
            var schoolExists = await _unitOfWork.Repository<School>().Query().AnyAsync(s => s.SchoolId == invitation.SchoolId);
            if (!schoolExists)
            {
                response.IsSuccess = false;
                response.StatusCode = 404;
                response.Message = "The associated school record could not be found.";
                return response;
            }

            // 3. Prevent duplicate account registrations for the same Email
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                response.IsSuccess = false;
                response.StatusCode = 400;
                response.Message = "An account with this email address already exists.";
                return response;
            }

            // 4. Create AppUser instance mapped to Identity Core rules
            var user = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                FullName = model.FullName,
                Address = model.Address,
                Gender = model.Gender,
                ProfileImageUrl = model.ProfileImageUrl,
                AadharNumber = model.AadharNumber,
                FatherName = model.FatherName,
                DateOfBirth = model.DateOfBirth,
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            };

            // Use UserManager to compute security hash and save the user
            var createUserResult = await _userManager.CreateAsync(user, model.Password);
            if (!createUserResult.Succeeded)
            {
                response.IsSuccess = false;
                response.StatusCode = 400;
                response.Message = string.Join(" ", createUserResult.Errors.Select(e => e.Description));
                return response;
            }
            const string roleName = "Principal";
            // Assign Role membership context
            await _userManager.AddToRoleAsync(user, roleName);

            // 5. Establish the Principal concrete database entry mapped to the School context
            // Generating an automated sequential code format for internal identifiers
            var randomSuffix = new Random().Next(1000, 9999);
            string employeeCode = $"PRN-{DateTime.UtcNow.Year}-{randomSuffix}";

            var principal = new Principal
            {
                PrincipalId = Guid.NewGuid(),
                UserId = user.Id,
                EmployeeCode = employeeCode,
                JoiningDate = DateTime.UtcNow.Date,

                // BaseEntity fields integration mapping tracking context parameters
                SchoolId = invitation.SchoolId,
                CreatedById = user.Id, // Self-created via setup link workflow
                CreatedDate = DateTime.UtcNow
            };

            await _unitOfWork.Repository<Principal>().AddAsync(principal);

            // 6. Invalidate invitation token link 
            invitation.IsUsed = true;
            await _unitOfWork.Repository<SchoolAdminInvitations>().UpdateAsync(invitation);

            // 7. Update status tracker property flag on the main School entity if necessary
            var school = await _unitOfWork.Repository<School>().Query().FirstOrDefaultAsync(s => s.SchoolId == invitation.SchoolId);
            if (school != null)
            {
                school.IsSchoolAdminCreated = true;
                await _unitOfWork.Repository<School>().UpdateAsync(school);
            }

            // Commit transaction scope pipeline securely
            await _unitOfWork.SaveChangesAsync();

            response.IsSuccess = true;
            response.StatusCode = 200;
            response.Message = "Account registration complete. Welcome aboard!";
            return response;
        }
    }
}
