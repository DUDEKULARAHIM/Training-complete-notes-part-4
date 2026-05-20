using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CourseLibrary.Models
{
    [Table("Course")]
    public class Course
    {
        [Key]
        [Column(TypeName = "CHAR(3)")]
        public string CourseId { get; set; }
        [Column(TypeName = "VARCHAR(20)")]
        [Required]
        public string CourseTitle { get; set; }
        public int Duration { get; set; }
    }
}
