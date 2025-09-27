using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademyDb3.Models
{
    public class GroupLecture
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }



        [Required]
        public int GroupId { get; set; }
        public Group Group { get; set; } = null!;

        [Required]
        public int LectureId { get; set; }
        public Lecture Lecture { get; set; } = null!;


    }
}
