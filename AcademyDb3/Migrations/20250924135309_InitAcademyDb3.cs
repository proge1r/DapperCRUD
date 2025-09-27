using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyDb3.Migrations
{
    /// <inheritdoc />
    public partial class InitAcademyDb3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Curators",
                columns: table => new
                {
                    curators_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    curators_name = table.Column<string>(type: "NVARCHAR(MAX)", nullable: false),
                    curators_surname = table.Column<string>(type: "NVARCHAR(MAX)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Curators", x => x.curators_id);
                    table.CheckConstraint("CK_Curators_Name", "[curators_name] <> ''");
                    table.CheckConstraint("CK_Curators_Surname", "[curators_surname] <> ''");
                });

            migrationBuilder.CreateTable(
                name: "Faculties",
                columns: table => new
                {
                    faculties_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    faculties_name = table.Column<string>(type: "NVARCHAR(100)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Faculties", x => x.faculties_id);
                    table.CheckConstraint("CK_Faculties_Name", "[faculties_name] <> ''");
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    students_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    students_name = table.Column<string>(type: "NVARCHAR(MAX)", nullable: false),
                    students_surname = table.Column<string>(type: "NVARCHAR(MAX)", nullable: false),
                    students_rating = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.students_id);
                    table.CheckConstraint("CK_Students_Name", "[students_name] <> ''");
                    table.CheckConstraint("CK_Students_Rating", "[students_rating] >= 1 AND [students_rating] <= 5");
                    table.CheckConstraint("CK_Students_Surname", "[students_surname] <> ''");
                });

            migrationBuilder.CreateTable(
                name: "Subjects",
                columns: table => new
                {
                    subjects_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    subjects_name = table.Column<string>(type: "NVARCHAR(100)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjects", x => x.subjects_id);
                    table.CheckConstraint("CK_Subjects_Name", "[subjects_name] <> ''");
                });

            migrationBuilder.CreateTable(
                name: "Teachers",
                columns: table => new
                {
                    teachers_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    teachers_is_professor = table.Column<bool>(type: "BIT", nullable: false, defaultValue: false),
                    teachers_name = table.Column<string>(type: "NVARCHAR(MAX)", nullable: false),
                    teachers_surname = table.Column<string>(type: "NVARCHAR(MAX)", nullable: false),
                    teachers_salary = table.Column<decimal>(type: "MONEY", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teachers", x => x.teachers_id);
                    table.CheckConstraint("CK_Teachers_Name", "[teachers_name] <> ''");
                    table.CheckConstraint("CK_Teachers_Salary", "[teachers_salary] > 0");
                    table.CheckConstraint("CK_Teachers_Surname", "[teachers_surname] <> ''");
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    departments_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    departments_building = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    departments_financing = table.Column<decimal>(type: "MONEY", nullable: false, defaultValue: 0m),
                    departments_name = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    departments_faculty_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.departments_id);
                    table.CheckConstraint("CK_Departments_Building", "[departments_building] >= 1 AND [departments_building] <= 5 ");
                    table.CheckConstraint("CK_Departments_Financing", "[departments_financing] >= 0 ");
                    table.CheckConstraint("CK_Departments_Name", "[departments_name] <> ''");
                    table.ForeignKey(
                        name: "FK_Departments_Faculties_departments_faculty_id",
                        column: x => x.departments_faculty_id,
                        principalTable: "Faculties",
                        principalColumn: "faculties_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Lectures",
                columns: table => new
                {
                    lectures_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    lectures_date = table.Column<DateTime>(type: "DATE", nullable: false),
                    lectures_subject_id = table.Column<int>(type: "int", nullable: false),
                    lectures_teacher_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lectures", x => x.lectures_id);
                    table.CheckConstraint("CK_Lectures_Date", "[lectures_date] <= CAST(GETDATE() AS DATE)");
                    table.ForeignKey(
                        name: "FK_Lectures_Subjects_lectures_subject_id",
                        column: x => x.lectures_subject_id,
                        principalTable: "Subjects",
                        principalColumn: "subjects_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Lectures_Teachers_lectures_teacher_id",
                        column: x => x.lectures_teacher_id,
                        principalTable: "Teachers",
                        principalColumn: "teachers_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table => new
                {
                    groups_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    groups_name = table.Column<string>(type: "NVARCHAR(10)", nullable: false),
                    groups_year = table.Column<int>(type: "int", nullable: false),
                    groups_department_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groups", x => x.groups_id);
                    table.CheckConstraint("CK_Groups_Name", "[groups_name] <> ''");
                    table.CheckConstraint("CK_Groups_Year", "[groups_year] >= 1 AND [groups_year] <= 5");
                    table.ForeignKey(
                        name: "FK_Groups_Departments_groups_department_id",
                        column: x => x.groups_department_id,
                        principalTable: "Departments",
                        principalColumn: "departments_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GroupsCurators",
                columns: table => new
                {
                    groups_curators_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    groups_curators_curator_id = table.Column<int>(type: "int", nullable: false),
                    groups_curators_group_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupsCurators", x => x.groups_curators_id);
                    table.ForeignKey(
                        name: "FK_GroupsCurators_Curators_groups_curators_curator_id",
                        column: x => x.groups_curators_curator_id,
                        principalTable: "Curators",
                        principalColumn: "curators_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GroupsCurators_Groups_groups_curators_group_id",
                        column: x => x.groups_curators_group_id,
                        principalTable: "Groups",
                        principalColumn: "groups_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GroupsLectures",
                columns: table => new
                {
                    groups_lectures_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    groups_lectures_group_id = table.Column<int>(type: "int", nullable: false),
                    groups_lectures_lecture_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupsLectures", x => x.groups_lectures_id);
                    table.ForeignKey(
                        name: "FK_GroupsLectures_Groups_groups_lectures_group_id",
                        column: x => x.groups_lectures_group_id,
                        principalTable: "Groups",
                        principalColumn: "groups_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GroupsLectures_Lectures_groups_lectures_lecture_id",
                        column: x => x.groups_lectures_lecture_id,
                        principalTable: "Lectures",
                        principalColumn: "lectures_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GroupsStudents",
                columns: table => new
                {
                    groups_students_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    groups_students_group_id = table.Column<int>(type: "int", nullable: false),
                    groups_students_student_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupsStudents", x => x.groups_students_id);
                    table.ForeignKey(
                        name: "FK_GroupsStudents_Groups_groups_students_group_id",
                        column: x => x.groups_students_group_id,
                        principalTable: "Groups",
                        principalColumn: "groups_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GroupsStudents_Students_groups_students_student_id",
                        column: x => x.groups_students_student_id,
                        principalTable: "Students",
                        principalColumn: "students_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Departments_departments_faculty_id",
                table: "Departments",
                column: "departments_faculty_id");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_departments_name",
                table: "Departments",
                column: "departments_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Faculties_faculties_name",
                table: "Faculties",
                column: "faculties_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Groups_groups_department_id",
                table: "Groups",
                column: "groups_department_id");

            migrationBuilder.CreateIndex(
                name: "IX_Groups_groups_name",
                table: "Groups",
                column: "groups_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GroupsCurators_groups_curators_curator_id",
                table: "GroupsCurators",
                column: "groups_curators_curator_id");

            migrationBuilder.CreateIndex(
                name: "IX_GroupsCurators_groups_curators_group_id",
                table: "GroupsCurators",
                column: "groups_curators_group_id");

            migrationBuilder.CreateIndex(
                name: "IX_GroupsLectures_groups_lectures_group_id",
                table: "GroupsLectures",
                column: "groups_lectures_group_id");

            migrationBuilder.CreateIndex(
                name: "IX_GroupsLectures_groups_lectures_lecture_id",
                table: "GroupsLectures",
                column: "groups_lectures_lecture_id");

            migrationBuilder.CreateIndex(
                name: "IX_GroupsStudents_groups_students_group_id",
                table: "GroupsStudents",
                column: "groups_students_group_id");

            migrationBuilder.CreateIndex(
                name: "IX_GroupsStudents_groups_students_student_id",
                table: "GroupsStudents",
                column: "groups_students_student_id");

            migrationBuilder.CreateIndex(
                name: "IX_Lectures_lectures_subject_id",
                table: "Lectures",
                column: "lectures_subject_id");

            migrationBuilder.CreateIndex(
                name: "IX_Lectures_lectures_teacher_id",
                table: "Lectures",
                column: "lectures_teacher_id");

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_subjects_name",
                table: "Subjects",
                column: "subjects_name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GroupsCurators");

            migrationBuilder.DropTable(
                name: "GroupsLectures");

            migrationBuilder.DropTable(
                name: "GroupsStudents");

            migrationBuilder.DropTable(
                name: "Curators");

            migrationBuilder.DropTable(
                name: "Lectures");

            migrationBuilder.DropTable(
                name: "Groups");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Subjects");

            migrationBuilder.DropTable(
                name: "Teachers");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Faculties");
        }
    }
}
