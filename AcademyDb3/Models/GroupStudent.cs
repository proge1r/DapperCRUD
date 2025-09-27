using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademyDb3.Models
{
    public class GroupStudent //N:M
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }



        [Required]
        public int GroupId { get; set; }
        public Group Group { get; set; } = null!;

        [Required]
        public int StudentId { get; set; }  //FK
        public Student Student { get; set; } = null!; //навигационное свойство

    }
}
