using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniversityManagement.Models
{
    public class Student
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "The student's name is a required field.")]
        [StringLength(50, ErrorMessage = "The name cannot exceed 50 characters.")]
        public string Name { get; set; }

        [StringLength(200, ErrorMessage = "The address cannot exceed 200 characters.")]
        public string Address { get; set; }

        [Display(Name = "The affiliated campus")]
        public int? CampusID { get; set; }

        [ForeignKey("CampusID")]
        public virtual UniversityCampus Campus { get; set; }
    }
}