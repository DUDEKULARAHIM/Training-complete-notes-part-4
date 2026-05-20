using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace POLibrary.Models
{
    [Table("Supplier")]
    public class Supplier
    {
        [Key]
        [Column(TypeName = "CHAR(3)")]
        public string SuplNo { get; set; }
        public virtual ICollection<POMaster> POMasters { get; set; } = new List<POMaster>();
    }
}
