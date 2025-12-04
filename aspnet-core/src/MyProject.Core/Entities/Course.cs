using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Entities
{
    public class Course
    {
        public int Id { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string InstructorName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        // One Course → Many Feedbacks
        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    }
}
