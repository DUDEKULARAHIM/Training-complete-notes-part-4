using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace POLibrary.Models
{
    [Table("POMaster")]
    public class POMaster
    {
        [Key]
        [Column(TypeName = "CHAR(4)")]
        public string PONo { get; set; }
        [Column(TypeName = "DATETIME")]
        public DateTime PODate { get; set; }
        [Column(TypeName = "CHAR(3)")]
        [ForeignKey("SuplNoNavigation")]
        public string SuplNo { get; set; }

        public virtual Supplier? SuplNoNavigation { get; set; }
        public virtual ICollection<PODetail> PODetails { get; set; } = new List<PODetail>();
    }

}
