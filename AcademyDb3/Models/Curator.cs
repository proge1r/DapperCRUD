using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademyDb3.Models
{
    public class Curator
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column( TypeName = "NVARCHAR(50)")]
        public string Name { get; set; } = null!;

        [Required]
        [Column(TypeName = "NVARCHAR(50)")]
        public string Surname { get; set; } = null!;


        public ICollection<GroupCurator> GroupsCurators { get; set; } = new List<GroupCurator>();
    }
}
