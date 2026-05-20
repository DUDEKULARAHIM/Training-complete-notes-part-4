using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace StudentLibrary.Models
{
    [Table("Batch")]
    public class Batch
    {
        [Key]
        [Column(TypeName = "CHAR(4)")]
        public string BatchId { get; set; }
        
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
