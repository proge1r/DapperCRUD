using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademyDb3.Models
{
    public class Group
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column( TypeName = "NVARCHAR(10)")]
        public string Name { get; set; } = null!;

        [Required]
        [Range(1, 5, ErrorMessage = "Year must be between 1 and 5")]
        public int Year { get; set; }


        [Required]
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!; // навигационное свойство


        public ICollection<GroupStudent> GroupsStudents {  get; set; } = new List<GroupStudent>();

        public ICollection<GroupCurator> GroupsCurators { get; set; } = new List<GroupCurator>();

        public ICollection<GroupLecture> GroupsLectures { get; set; } = new List<GroupLecture>();

    }
}
