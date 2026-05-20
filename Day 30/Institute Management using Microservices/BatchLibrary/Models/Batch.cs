using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BatchLibrary.Models
{
    [Table("Batch")]
    public class Batch
    {
        [Key]
        [Column(TypeName = "CHAR(4)")]
        public string BatchId { get; set; }
        [Column(TypeName = "CHAR(3)")]
        [ForeignKey("CourseIdNavigation")]
        public string CourseId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public virtual Course? CourseIdNavigation { get; set; }
    }
}
