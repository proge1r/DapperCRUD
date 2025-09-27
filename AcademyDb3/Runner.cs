using AcademyDb3.Models;
using AcademyDb3.Repositories;
using Microsoft.Data.SqlClient;
using System;

namespace AcademyDb3
{
    public class Runner
    {
        public static void Run()
        {
            string connectionString = "YourConnectionStringHere";
            var repo = new StudentRepo(connectionString);

            //-------------------- CREATE ----------------------------------------------------------
            // add student
            var student = new Student { Name = "ASdsSdp", Surname = "Allenas", Rating = 3 };
            repo.AddStudent(student);

            //add department
            var department = new Department
            {
                Name = "Software Development",
                Building = 1,
                Financing = 120000,
                FacultyId = 1
            };
            repo.AddDepartment(department);

            //add group
            var group = new Group { Name = "D101", Year = 5, DepartmentId = department.Id };
            repo.AddGroup(group);

            //add subject
            var subject = new Subject { Name = "Algorithms" };
            repo.AddSubject(subject);



            //-------------------- READ ----------------------------------------------------------
            Console.WriteLine(string.Join(", ", repo.GetBuildingsWithFundingOver100000()));
            Console.WriteLine(string.Join(", ", repo.GetGroupsWithMoreThan10L()));
            Console.WriteLine(string.Join(", ", repo.GetGroupsWithHigherRatingThanD221()));

            foreach (var t in repo.GetTeachersAboveAvgProfessorSalary())
            { 
                Console.WriteLine($"{t.Name} {t.Surname}");
            }

            Console.WriteLine(string.Join(", ", repo.GetGroupsWithMoreThanOneCurators()));
            Console.WriteLine(string.Join(", ", repo.GetGroupsBelowMinRating()));




            //-------------------- UPDATE ----------------------------------------------------------
            student.Name = "David";
            student.Name = "Allen";
            student.Rating = 4;
            repo.UpdateStudent(student);

            group.Name = "D221";
            repo.UpdateGroup(group);



            //-------------------- DELETE ----------------------------------------------------------
            repo.DeleteStudent(student.Id);

            Console.WriteLine("All operations executed successfully.");
        }
    }
}
