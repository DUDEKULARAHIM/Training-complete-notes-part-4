using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SupplierLibrary.Models
{
    [Table("Supplier")]
    public class Supplier
    {
        [Key]
        [Column(TypeName = "CHAR(3)")]
        public string SuplNo { get; set; }
        [Required]
        [Column(TypeName = "VARCHAR(30)")]
        public string SuplName { get; set; }
        [Column(TypeName = "VARCHAR(50)")]
        public string SuplAddress { get; set; }
    }
}
