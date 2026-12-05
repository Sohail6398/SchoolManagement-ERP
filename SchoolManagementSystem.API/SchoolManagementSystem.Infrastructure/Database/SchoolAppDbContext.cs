using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Core.ApplicationUser;
using SchoolManagementSystem.Core.Entities;
using SchoolManagementSystem.Core.Entities.Authorization;
using SchoolManagementSystem.Core.Entities.Education;
using SchoolManagementSystem.Core.Entities.Examination;
using SchoolManagementSystem.Core.Entities.SchoolEntities;
using SchoolManagementSystem.Core.Entities.StudentsEntities;
using SchoolManagementSystem.Core.Entities.TeacherEntities;
using SchoolManagementSystem.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Infrastructure.Database
{
    public class SchoolAppDbContext: IdentityDbContext<AppUser, AppRole, string>
    {
        private readonly ISchoolContext _schoolContext;

        public SchoolAppDbContext(
        DbContextOptions<SchoolAppDbContext> options,
        ISchoolContext schoolContext)
        : base(options)
        {
            _schoolContext = schoolContext;
        }

        private Guid CurrentSchoolId => _schoolContext?.SchoolId ?? Guid.Empty;


        #region Database Entities
        // =================== SCHOOL ===================
        public DbSet<School> Schools { get; set; }
        public DbSet<SchoolDocuments> SchoolDocuments { get; set; }
        public DbSet<EmailVerification> EmailVerifications { get; set; }
        public DbSet<SchoolAdminInvitations> SchoolAdminInvitations { get; set; }
        // =================== USERS ====================
        public DbSet<Students> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Principal> Principals { get; set; }

        // =================== ACADEMICS ===================
        public DbSet<Classes> Classes { get; set; }
        public DbSet<Subjects> Subjects { get; set; }
        public DbSet<ClassSubjects> ClassSubjects { get; set; }

        // =================== EXAMS ===================
        public DbSet<ExamType> ExamTypes { get; set; }
        public DbSet<Examination> Examinations { get; set; }
        public DbSet<ExamSubjects> ExamSubjects { get; set; }
        public DbSet<StudentResult> StudentResults { get; set; }

        // =================== ATTENDANCE ===================
        public DbSet<StudentAttendance> StudentAttendances { get; set; }

        // =================== DOCUMENTS ===================
        public DbSet<StudentDocuments> StudentDocuments { get; set; }
        public DbSet<StudentDocumentType> StudentDocumentTypes { get; set; }

        public DbSet<TeacherDocuments> TeacherDocuments { get; set; }
        public DbSet<TeacherDocumentType> TeacherDocumentTypes { get; set; }
        public DbSet<TeacherQualification> TeacherQualifications { get; set; }

        public DbSet<TeacherDepartment> TeacherDepartments { get; set; }

        // =================== AUTHORIZATION ===================
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }

        #endregion

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            #region Global SchoolIdFilter
            // ===============================
            // GLOBAL SCHOOL FILTER (MULTI-TENANT)
            // ===============================
            builder.Entity<Students>().HasQueryFilter(x => x.SchoolId == _schoolContext!.SchoolId);
            builder.Entity<Teacher>().HasQueryFilter(x => x.SchoolId == _schoolContext!.SchoolId);
            builder.Entity<Staff>().HasQueryFilter(x => x.SchoolId == _schoolContext!.SchoolId);
            builder.Entity<Principal>().HasQueryFilter(x => x.SchoolId == _schoolContext!.SchoolId);
            builder.Entity<Classes>().HasQueryFilter(x => x.SchoolId == _schoolContext!.SchoolId);
            builder.Entity<Subjects>().HasQueryFilter(x => x.SchoolId == _schoolContext!.SchoolId);
            builder.Entity<ClassSubjects>().HasQueryFilter(x => x.SchoolId == _schoolContext!.SchoolId);
            builder.Entity<StudentAttendance>().HasQueryFilter(x => x.SchoolId == _schoolContext!.SchoolId);
            builder.Entity<Examination>().HasQueryFilter(x => x.SchoolId == _schoolContext!.SchoolId);
            builder.Entity<ExamSubjects>().HasQueryFilter(x => x.SchoolId == _schoolContext!.SchoolId);
            builder.Entity<StudentResult>().HasQueryFilter(x => x.SchoolId == _schoolContext!.SchoolId);
            builder.Entity<TeacherQualification>().HasQueryFilter(x => x.SchoolId == _schoolContext!.SchoolId);
            builder.Entity<TeacherDocuments>().HasQueryFilter(x => x.SchoolId == _schoolContext!.SchoolId);
            builder.Entity<StudentDocuments>().HasQueryFilter(x => x.SchoolId == _schoolContext!.SchoolId);
            builder.Entity<SchoolDocuments>().HasQueryFilter(x => x.SchoolId == _schoolContext!.SchoolId);
            #endregion
            // =====================================================
            // Audit RELATIONSHIPS
            // =====================================================
            ConfigureAuditRelation(builder);


            // =====================================================
            // APPUSER RELATIONSHIPS
            // =====================================================
            builder.Entity<Students>()
                .HasOne(x => x.User)
                .WithOne(x => x.Student)
                .HasForeignKey<Students>(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.Entity<Teacher>()
                .HasOne(x => x.User)
                .WithOne(x => x.Teacher)
                .HasForeignKey<Teacher>(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Staff>()
                .HasOne(x => x.User)
                .WithOne(x => x.Staff)
                .HasForeignKey<Staff>(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Principal>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // =====================================================
            // CLASS – SUBJECT (MANY-TO-MANY)
            // =====================================================
            builder.Entity<ClassSubjects>()
                .HasOne(x => x.Class)
                .WithMany()
                .HasForeignKey(x => x.ClassId);

            builder.Entity<ClassSubjects>()
                .HasOne(x => x.Subject)
                .WithMany()
                .HasForeignKey(x => x.SubjectId)
                .OnDelete(DeleteBehavior.NoAction);

            // =====================================================
            // EXAM – SUBJECT
            // =====================================================
            builder.Entity<ExamSubjects>()
                .HasOne(x => x.Exam)
                .WithMany()
                .HasForeignKey(x => x.ExamId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ExamSubjects>()
                .HasOne(x => x.Subject)
                .WithMany()
                .HasForeignKey(x => x.SubjectId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<StudentAttendance>()
                .HasOne(x => x.Student)
                .WithMany(x => x.Attendances)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<StudentResult>()
                .HasOne(x => x.Student)
                .WithMany()
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<StudentResult>()
                .HasOne(x => x.Exam)
                .WithMany()
                .HasForeignKey(x => x.ExamId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<StudentResult>()
                .HasOne(x => x.Subject)
                .WithMany()
                .HasForeignKey(x => x.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Teacher>()
                .HasOne(x => x.Department)
                .WithMany()
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TeacherQualification>()
                .HasOne(x => x.Teacher)
                .WithMany()
                .HasForeignKey(x => x.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TeacherDocuments>()
                .HasOne(x => x.Teacher)
                .WithMany()
                .HasForeignKey(x => x.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<StudentDocuments>()
                .HasOne(x => x.Student)
                .WithMany()
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<StudentDocuments>()
                .HasOne(x => x.StudentDocumentType)
                .WithMany()
                .HasForeignKey(x => x.StudentDocumentTypeId)
                .OnDelete(DeleteBehavior.Restrict);



            builder.Entity<School>()
                .HasOne(x => x.AprovedBy)
                .WithMany()
                .HasForeignKey(x => x.AprovedById)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<School>()
                .HasOne(x => x.UpdatedBy)
                .WithMany()
                .HasForeignKey(x => x.UpdatedById)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<SchoolDocuments>()
                .HasOne(x => x.School)
                .WithMany(x => x.SchoolDocuments)
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            // =====================================================
            // PERMISSIONS
            // =====================================================
            builder.Entity<RolePermission>()
                .HasOne(x => x.Permission)
                .WithMany()
                .HasForeignKey(x => x.PermissionId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<RolePermission>()
                .HasOne<IdentityRole>()
                .WithMany()
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<RolePermission>()
                .HasOne(x => x.CreatedBy)
                .WithMany()
                .HasForeignKey(x => x.CreatedById)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<RolePermission>()
                .HasOne(x => x.UpdatedBy)
                .WithMany()
                .HasForeignKey(x => x.UpdatedById)
                .OnDelete(DeleteBehavior.NoAction);

            // =====================================================
            // UNIQUE CONSTRAINTS
            // =====================================================
            builder.Entity<Students>()
                .HasIndex(x => new { x.AdmissionNo, x.SchoolId }).IsUnique();

            builder.Entity<Teacher>()
                .HasIndex(x => new { x.EmployeeCode, x.SchoolId }).IsUnique();

            builder.Entity<StudentAttendance>()
                .HasIndex(x => new { x.StudentId, x.AttendanceDate, x.SchoolId }).IsUnique();

            builder.Entity<StudentResult>()
                .HasIndex(x => new { x.StudentId, x.ExamId, x.SubjectId, x.SchoolId }).IsUnique();

            builder.Entity<ClassSubjects>()
                .HasIndex(x => new { x.ClassId, x.SubjectId, x.SchoolId }).IsUnique();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.SchoolId = _schoolContext!.SchoolId;
                    entry.Entity.CreatedDate = DateTime.UtcNow;
                }

                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedDate = DateTime.UtcNow;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }

        private void ConfigureAuditRelation(ModelBuilder builder)
        {
            foreach (var entity in builder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(entity.ClrType))
                {
                    builder.Entity(entity.ClrType)
                        .HasOne(typeof(AppUser), "CreatedBy")
                        .WithMany()
                        .HasForeignKey("CreatedById")
                        .OnDelete(DeleteBehavior.Restrict);

                    builder.Entity(entity.ClrType)
                        .HasOne(typeof(AppUser), "UpdatedBy")
                        .WithMany()
                        .HasForeignKey("UpdatedById")
                        .OnDelete(DeleteBehavior.Restrict);
                }
            }
        }

    }
}
