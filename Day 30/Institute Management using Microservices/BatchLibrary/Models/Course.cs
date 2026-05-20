using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BatchLibrary.Models
{
    [Table("Course")]
    public class Course
    {
        [Key]
        [Column(TypeName = "CHAR(3)")]
        public string CourseId { get; set; }
       
        public virtual ICollection<Batch> Batches { get; set; } = new List<Batch>();
    }
}
