using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace StudentLibrary.Models
{
    [Table("Student")]
    public class Student
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int RollNo { get; set; }
        [Column(TypeName = "VARCHAR(30)")]
        [Required]
        public string StudentName { get; set; }
        [Column(TypeName = "CHAR(4)")]
        [ForeignKey("BatchIdNavigation")]
        public string BatchId { get; set; }
        [Column(TypeName = "MONEY")]
        public decimal TotalFee { get; set; }

        public virtual Batch? BatchIdNavigation { get; set; }
    }

}
