using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AcademyDb3.Models;
using Microsoft.EntityFrameworkCore;

namespace AcademyDb3
{
    public class AppDbContext : DbContext
    {
        public DbSet<Curator> Curators { get; set; } = null!;
        public DbSet<Faculty> Faculties { get; set; } = null!;
        public DbSet<Group> Groups { get; set; } = null!;
        public DbSet<GroupCurator> GroupsCurators { get; set; } = null!;
        public DbSet<GroupLecture> GroupsLectures { get; set; } = null!;
        public DbSet<GroupStudent> GroupsStudents { get; set; } = null!;
        public DbSet<Department> Departments { get; set; } = null!;
        public DbSet<Lecture> Lectures { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Subject> Subjects { get; set; } = null!;
        public DbSet<Teacher> Teachers { get; set; } = null!;


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-I5\\SQLEXPRESS;Database=AcademyDb3;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //////////////////// Tables ////////////////////
            //1. Curators
            modelBuilder.Entity<Curator>(entity =>
            {
                entity.ToTable("Curators", table =>
                {
                    table.HasCheckConstraint("CK_Curators_Name", "[curators_name] <> ''");
                    table.HasCheckConstraint("CK_Curators_Surname", "[curators_surname] <> ''");


                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("curators_id").ValueGeneratedOnAdd();

                entity.Property(e => e.Name).HasColumnName("curators_name").HasColumnType("NVARCHAR(MAX)").IsRequired();

                entity.Property(e => e.Surname).HasColumnName("curators_surname").HasColumnType("NVARCHAR(MAX)").IsRequired();
            });

            //3. Faculties
            modelBuilder.Entity<Faculty>(entity =>
            {
                entity.ToTable("Faculties", table =>
                {
                    table.HasCheckConstraint("CK_Faculties_Name", "[faculties_name] <> ''");

                });

                entity.HasKey(e =>e.Id);
                entity.Property(e => e.Id).HasColumnName("faculties_id").ValueGeneratedOnAdd();

                entity.Property(e => e.Name).HasColumnName("faculties_name").HasColumnType("NVARCHAR(100)").IsRequired();
                entity.HasIndex(e => e.Name).IsUnique();
            });

            //4. Groups
            modelBuilder.Entity<Group>(entity =>
            {
                entity.ToTable("Groups", table =>
                {
                    table.HasCheckConstraint("CK_Groups_Name", "[groups_name] <> ''");
                    table.HasCheckConstraint("CK_Groups_Year", "[groups_year] >= 1 AND [groups_year] <= 5");

                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("groups_id").ValueGeneratedOnAdd();

                entity.Property(e => e.Name).HasColumnName("groups_name").HasColumnType("NVARCHAR(10)").IsRequired();
                entity.HasIndex(e => e.Name).IsUnique();

                entity.Property(e => e.Year).HasColumnName("groups_year").IsRequired();

                entity.Property(e => e.DepartmentId).HasColumnName("groups_department_id").IsRequired();
            });

            //5. GroupsCurators
            modelBuilder.Entity<GroupCurator>(entity =>
            {
                entity.ToTable("GroupsCurators", table =>
                {

                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("groups_curators_id").ValueGeneratedOnAdd();

                entity.Property(e => e.CuratorId).HasColumnName("groups_curators_curator_id").IsRequired();

                entity.Property(e => e.GroupId).HasColumnName("groups_curators_group_id").IsRequired();





            });

            //6. GroupsLectures
            modelBuilder.Entity<GroupLecture>(entity =>
            {
                entity.ToTable("GroupsLectures", table =>
                {

                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("groups_lectures_id").ValueGeneratedOnAdd();

                entity.Property(e => e.GroupId).HasColumnName("groups_lectures_group_id").IsRequired();

                entity.Property(e => e.LectureId).HasColumnName("groups_lectures_lecture_id").IsRequired();



            });

            //7. GroupsStudents
            modelBuilder.Entity<GroupStudent>(entity =>
            {
                entity.ToTable("GroupsStudents", table =>
                {

                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("groups_students_id").ValueGeneratedOnAdd();

                entity.Property(e => e.GroupId).HasColumnName("groups_students_group_id").IsRequired();

                entity.Property(e => e.StudentId).HasColumnName("groups_students_student_id").IsRequired();


            });

            //2. Departments
            modelBuilder.Entity<Department>(entity =>
            {
                entity.ToTable("Departments", table =>
                {
                    table.HasCheckConstraint("CK_Departments_Building", "[departments_building] >= 1 AND [departments_building] <= 5 ");
                    table.HasCheckConstraint("CK_Departments_Financing", "[departments_financing] >= 0 ");
                    table.HasCheckConstraint("CK_Departments_Name", "[departments_name] <> ''");

                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("departments_id").ValueGeneratedOnAdd();

                entity.Property(e => e.Building).HasColumnName("departments_building").IsRequired();

                entity.Property(e => e.Financing).HasColumnName("departments_financing").HasColumnType("MONEY").IsRequired().HasDefaultValue(0);

                entity.Property(e => e.Name).HasColumnName("departments_name").HasColumnType("NVARCHAR(100)").IsRequired();
                entity.HasIndex(e => e.Name).IsUnique();

                entity.Property(e => e.FacultyId).HasColumnName("departments_faculty_id").IsRequired();

            });

            //8. Lectures
            modelBuilder.Entity<Lecture>(entity =>
            {
                entity.ToTable("Lectures", table =>
                {
                    table.HasCheckConstraint("CK_Lectures_Date", "[lectures_date] <= CAST(GETDATE() AS DATE)");

                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("lectures_id").ValueGeneratedOnAdd();

                entity.Property(e => e.Date).HasColumnName("lectures_date").HasColumnType("DATE").IsRequired();

                entity.Property(e => e.SubjectId).HasColumnName("lectures_subject_id").IsRequired();

                entity.Property(e => e.TeacherId).HasColumnName("lectures_teacher_id").IsRequired();
            });

            //9. Students
            modelBuilder.Entity<Student>(entity =>
            {
                entity.ToTable("Students", table =>
                {
                    table.HasCheckConstraint("CK_Students_Name", "[students_name] <> ''");
                    table.HasCheckConstraint("CK_Students_Rating", "[students_rating] >= 1 AND [students_rating] <= 5");
                    table.HasCheckConstraint("CK_Students_Surname", "[students_surname] <> ''");

                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("students_id").ValueGeneratedOnAdd();

                entity.Property(e => e.Name).HasColumnName("students_name").HasColumnType("NVARCHAR(MAX)").IsRequired(); // why use the MAX?

                entity.Property(e => e.Rating).HasColumnName("students_rating").IsRequired();

                entity.Property(e => e.Surname).HasColumnName("students_surname").HasColumnType("NVARCHAR(MAX)").IsRequired(); // why use the MAX?
            });

            //10. Subjects
            modelBuilder.Entity<Subject>(entity =>
            {
                entity.ToTable("Subjects", table =>
                {
                    table.HasCheckConstraint("CK_Subjects_Name", "[subjects_name] <> ''");

                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("subjects_id").ValueGeneratedOnAdd();

                entity.Property(e => e.Name).HasColumnName("subjects_name").HasColumnType("NVARCHAR(100)").IsRequired();
                entity.HasIndex(e => e.Name).IsUnique();

            });

            //11. Teachers
            modelBuilder.Entity<Teacher>(entity =>
            {
                entity.ToTable("Teachers", table =>
                {
                    table.HasCheckConstraint("CK_Teachers_Name", "[teachers_name] <> ''");
                    table.HasCheckConstraint("CK_Teachers_Surname", "[teachers_surname] <> ''");
                    table.HasCheckConstraint("CK_Teachers_Salary", "[teachers_salary] > 0");

                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("teachers_id").ValueGeneratedOnAdd();

                entity.Property(e => e.Name).HasColumnName("teachers_name").HasColumnType("NVARCHAR(MAX)").IsRequired();

                entity.Property(e => e.Surname).HasColumnName("teachers_surname").HasColumnType("NVARCHAR(MAX)").IsRequired();

                entity.Property(e => e.IsProfessor).HasColumnName("teachers_is_professor").HasColumnType("BIT").HasDefaultValue(0).IsRequired();

                entity.Property(e => e.Salary).HasColumnName("teachers_salary").HasColumnType("MONEY").IsRequired();

            });












            /////////////////// Relataionships /////////////////
            //////////////// 1:N ////////////////
            // Faculty 1:N Departments
            modelBuilder.Entity<Department>()
                .HasOne(d => d.Faculty)
                .WithMany(f => f.Departments)
                .HasForeignKey(d => d.FacultyId)
                .OnDelete(DeleteBehavior.Cascade);

            // Department 1:N Groups
            modelBuilder.Entity<Group>()
                .HasOne(g => g.Department)
                .WithMany(d => d.Groups)
                .HasForeignKey(g => g.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Subject 1:N Lectures
            modelBuilder.Entity<Lecture>()
                .HasOne(l => l.Subject)
                .WithMany(s => s.Lectures)
                .HasForeignKey(l => l.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Teacher 1:N Lectures
            modelBuilder.Entity<Lecture>()
                .HasOne(l => l.Teacher)
                .WithMany(t => t.Lectures)
                .HasForeignKey(l => l.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);


            //////////////// M:N ////////////////
            // GroupsStudents N:M - Group <-> Student
            modelBuilder.Entity<GroupStudent>()
                .HasOne(gs => gs.Student)
                .WithMany(g => g.GroupsStudents)
                .HasForeignKey(gs => gs.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<GroupStudent>()
                .HasOne(gs => gs.Group)
                .WithMany(g => g.GroupsStudents)
                .HasForeignKey(gs => gs.GroupId)
                .OnDelete(DeleteBehavior.Cascade);

            // GroupsCurator N:M - Group <-> Curator
            modelBuilder.Entity<GroupCurator>()
               .HasOne(gc => gc.Group)
               .WithMany(g => g.GroupsCurators)
               .HasForeignKey(gc => gc.GroupId)
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<GroupCurator>()
                .HasOne(gc => gc.Curator)
                .WithMany(c => c.GroupsCurators)
                .HasForeignKey(gc => gc.CuratorId)
                .OnDelete(DeleteBehavior.Cascade);

            // 5. GroupLecture N:M - Group <-> Lecture
            modelBuilder.Entity<GroupLecture>()
                .HasOne(gl => gl.Group)
                .WithMany(g => g.GroupsLectures)
                .HasForeignKey(gl => gl.GroupId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<GroupLecture>()
                .HasOne(gl => gl.Lecture)
                .WithMany(l => l.GroupsLectures)
                .HasForeignKey(gl => gl.LectureId)
                .OnDelete(DeleteBehavior.Cascade);
























        }
    }
}
