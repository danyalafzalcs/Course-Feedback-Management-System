using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Dtos
{
    public class CourseDto
    {
        public int Id {  get; set; }
        public string CourseName { get; set; }
        public string InstructorName { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateUpdateCourseDto
    {
        [Required]
        [StringLength(128)]
        public string CourseName { get; set; } = string.Empty;

        [Required]
        [StringLength(128)]
        public string InstructorName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }

   


}
