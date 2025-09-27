using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections;

namespace AcademyDb3.Models
{
    public class Department
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column ( TypeName = "NVARCHAR(100)")]
        [Range(1,5, ErrorMessage = "Building must be between 1 and 5")]
        public int Building { get; set; }

        [Required]
        [Column( TypeName = "MONEY")]
        public decimal Financing { get; set; }

        [Required]
        [Column(TypeName = "NVARCHAR(100)")]
        public string Name { get; set; } = null!;





        [Required]
        public int FacultyId { get; set; }
        public Faculty Faculty { get; set; } = null!;


        public ICollection<Group> Groups { get; set; } = new List<Group>(); // навигационное свойство 1:N



    }
}
