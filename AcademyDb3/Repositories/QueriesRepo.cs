using Microsoft.Data.SqlClient;
using Dapper;
using AcademyDb3.Models;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.Tokens;

namespace AcademyDb3.Repositories
{
    public class StudentRepo
    {
        private readonly string _connectionString;

        public StudentRepo(string connectionString)
        {
            _connectionString = connectionString;
        }



        //--------------------- Create ------------------------------------------------------------------------------------
        //add student
        public void AddStudent (Student student)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
                INSET INTO Students (students_name, students_surname, students_rating)
                VALUES (@Name, @Surname, @Rating)
                ";
            connection.Execute(sql, student);
        }

        //add department
        public void AddDepartment(Department department)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
                INSERT INTO Departments(departments_name, departments_building, departments_financing, departments_faculty_id)
                VALUES (@Name, @Building, @Financing, @FacultyId)
                ";
            connection.Execute(sql, department);
        }


        // add group
        public void AddGroup(Group group)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
                    INSERT INTO Groups (groups_name, groups_year, groups_department_id)
                    VALUES (@Name, @Year, @DepartmentId)";
            connection.Execute(sql, group);
        }

        // add subject
        public void AddSubject(Subject subject)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
                    INSERT INTO Subjects (subjects_name)
                    VALUES (@Name)
                    ";
            connection.Execute(sql, subject);
        }









        //--------------------- Read ------------------------------------------------------------------------------------
        //0.Вывести номера корпусов, если суммарный фонд финансирования расположенных в них кафедр превышает 100000.
        public IEnumerable<int> GetBuildingsWithFundingOver100000()
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
                SELECT
                    d.departments_building
                FROM Departments d
                GROUP BY d.departments_building
                HAVING SUM(d.departments_funding) > 100000
                ";
            return connection.Query<int>(sql).ToList();
        }


        //1.Вывести названия групп 5-го курса кафедры «Software Development», которые имеют более 10 пар в первую неделю.
        public IEnumerable<string> GetGroupsWithMoreThan10L()
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
                SELECT
                    g.groups_name
                FROM Groups g
                JOIN Departments d ON g.groups_department_id = d.departments_id
                JOIN GroupsLectures gl ON g.groups_id = gl.groups_lectures_group_id
                JOIN Lecture l ON gl.groups_lectures_lecture_id = l.lectures_id
                WHERE g.groups_year = 5
                    AND d.departments_name = 'Sofrware Development'
                    AND DATEPART(WEEK, l.lectures_date) = 1
                GROUP BY g.groups_name
                HAVING COUNT(l.lectures_id) > 10
                ";
            return connection.Query<string>(sql).ToList();
        }


        //2.Вывести названия групп, имеющих рейтинг (средний рейтинг всех студентов группы) больше, чем рейтинг группы «D221».
        public IEnumerable<string> GetGroupsWithHigherRatingThanD221()
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
                WITH GroupRatings AS (
                    SELECT
                        g.groups_id
                    FROM Groups g
                    JOIN GroupsStudents gs ON g.groups_id = gs.groups_students_group_id
                    JOIN Students s ON gs.groups_students_student_id = s.student_id
                    GROUP BY g.groups_id, g.groups_name
                    )
                SELECT 
                    gr.groups_name
                FROM GroupRating gr
                WHERE gr.avg_rating > (
                    SELECT
                        avg_rating
                    FROM GroupRatings
                    WHERE groups_name = 'D221'
                        )";
            return connection.Query<string>(sql).ToList();
        }






        //3.Вывести фамилии и имена преподавателей, ставка которых выше средней ставки профессоров.
        public IEnumerable<(string Name, string Surname)> GetTeachersAboveAvgProfessorSalary()
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
                SELECT
                    t.teachers_name,
                    t.teachers_surname
                FROM Teachers t
                WHERE t.teachers_salary > (
                    SELECT AVG(t2.teachers_salary)
                    FROM Teachers t2
                    WHERE t2.teachers_is_professor = 1
";
            return connection.Query<(string, string)>(sql).ToList();
        }


        //4.Вывести названия групп, у которых больше одного куратора.
        public IEnumerable<string> GetGroupsWithMoreThanOneCurators()
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
                SELECT 
                    g.groups_name
                FROM Groups g
                JOIN GroupsCurators gc ON g.groups_id = gc.groups_curators_group_id
                GROUP BY g.groups_name
                HAVING COUNT(gc.groups_curator_curator_id) > 1
                ";
            return connection.Query<string>(sql).ToList();
        }


        //5.Вывести названия групп, имеющих рейтинг (средний рейтинг всех студентов группы) меньше, чем минимальный рейтинг групп 5-го курса.
        public IEnumerable<string> GetGroupsBelowMinRating()
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
                WITH GroupRatings AS (
                    SELECT 
                        g.groups_id,
                        g.groups_name,
                        g.groups_year,
                        AVG(s.students_rating) AS avg_rating
                    FROM Groups g
                    JOIN GroupsStudents gs ON g.groups_id = gs.groups_students_group_id
                    JOIN Students s ON gs.groups_stidents_student_id = s.students_id
                    GROUP BY g.groups_id, g.groups_name, g.groups_year
                )
                SELECT
                    gr.groups_name
                FROM GroupsRating gr
                WHERE gr.avg_rating <(
                    SELECT 
                        MIN(avg_rating)
                    FROM GroupRatings
                    WHERE groups_year = 5
                )
                ";
            return connection.Query<string>(sql).ToList();
        }





















        //--------------------- Update ------------------------------------------------------------------------------------
        // update student
        public void UpdateStudent(Student student)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
                UPDATE Students
                SET students_name = @Name,
                    students_surname = @Surname,
                    students_rating = @Rating
                WHERE students_id = @Id
                ";
            connection.Execute(sql, student);
        }


        //update group
        public void UpdateGroup(Group group)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
                UPDATE Groups
                SET groups_name = @Name,
                    groups_year = @Year,
                    groups_department_id = @DepartmentId
                WHERE groups_id = @Id
                     ";
            connection.Execute(sql, group);
        }

        //--------------------- Delete ------------------------------------------------------------------------------------
        // delete student by id
        public void DeleteStudent(int studentId)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
                    DELETE FROM Students
                    WHERE students_id = @Id
                ";
            int rowsAffected = connection.Execute(sql, new { Id = studentId });
            Console.WriteLine($"Rows deleted: {rowsAffected}");
        }




















    }
}
