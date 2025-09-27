using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademyDb3.Models
{
    public class Lecture
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column ( TypeName = "DATE")]
        public DateTime Date { get; set; }






        [Required]
        public int SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;

        [Required]
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;

        public ICollection<GroupLecture> GroupsLectures { get; set; } = new List<GroupLecture>();
    }
}
