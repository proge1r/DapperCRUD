using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademyDb3.Models
{
    public class Teacher
    {
        [Required]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column(TypeName = "BIT")]
        public bool IsProfessor { get; set; }

        [Required]
        [Column(TypeName = "NVARCHAR(MAX)")]
        public string Name { get; set; } = null!;

        [Required]
        [Column(TypeName = "NVARCHAR(MAX)")]
        public string Surname { get; set; } = null!;

        [Required]
        [Column(TypeName = "MONEY")]
        public decimal Salary { get; set; }



        public ICollection<Lecture> Lectures { get; set; } = new List<Lecture>();
    }
}
