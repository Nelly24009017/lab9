using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace UniversityManagement.Models
{
    public class UniversityCampus
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "The name of the campus is a required field.\r\n")]
        [StringLength(100, ErrorMessage = "The name of the campus cannot exceed 100 characters.")]
        public string Name { get; set; }

        public virtual ICollection<Student> Students { get; set; }
    }
}