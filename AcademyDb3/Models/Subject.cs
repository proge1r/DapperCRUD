using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademyDb3.Models
{
    public class Subject
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column( TypeName = "NVARCHAR(100)")]
        public string Name { get; set; } = null!;

        

        public ICollection<Lecture> Lectures { get; set; } = new List<Lecture>();

    }
}
